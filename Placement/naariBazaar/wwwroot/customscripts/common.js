const emailExpression = /^([A-Za-z0-9_\-\.])+\@([A-Za-z0-9_\-\.])+\.([A-Za-z]{2,4})$/;
const passwordExpression = /^(?=.*\d)(?=.*[A-Z])(?=.*[a-z])(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,20}$/;
let currentlyDisplayModal = '';
let alluserList = [];
//let specialKeys = new Array();
//specialKeys.push(8); //Backspace
//specialKeys.push(9); //Tab
//specialKeys.push(13); //Enter
//specialKeys.push(16); //Shift
//specialKeys.push(35); //End
//specialKeys.push(36); //Home
//specialKeys.push(37); //Left
//specialKeys.push(37); //Left arrow
//specialKeys.push(38); //Up arrow
//specialKeys.push(39); //Right
//specialKeys.push(39); //Right arrow
//specialKeys.push(40); //Down arrow
//specialKeys.push(46); //Delete
let specialKeys = [8, 9, 13, 16, 35, 36, 37, 38, 39, 40, 46];

let currentSortBy = "";
let currentSortOrder = "";
let currentSearchKey = "";
let ajaxLoad = false;

//#region Alled file types
const allowedFileTypes = {
    documents: ["csv", "xls", "xlsx", "xlsm", "ppt", "pptx", "doc", "docx", "pdf"
        , "application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        , "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/vnd.openxmlformats-officedocument.presentationml.presentation", "application/vnd.ms-excel"],
    images: ["jpg", "png", "jpeg", "bmp", "image/jpeg", "image/png", "image/jpg"]
}

//#endregion

//#region Allowed keys
function AllowNumericOnly(e) {
    let keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
    let ret = ((keyCode == 9) || (keyCode == 11) || (keyCode >= 48 && keyCode <= 57) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));
    return ret;
}

function AllowAlphaNumericOnly(e) {
    let keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
    let ret = ((keyCode == 9) || (keyCode == 11) || (keyCode >= 48 && keyCode <= 57) || (keyCode >= 65 && keyCode <= 90) || (keyCode >= 96 && keyCode <= 105) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));

    return ret;
}

function AllowTextOnly(e) {
    let keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
    let ret = ((keyCode >= 35 && keyCode <= 40) || (keyCode >= 65 && keyCode <= 90) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));

    return ret;
}

function AllowTextWithSpaceOnly(e) {
    let keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
    let ret = ((keyCode >= 35 && keyCode <= 40) || (keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));

    if (keyCode == 32)
        ret = true;

    return ret;
}
//#endregion

//#region validation methods
function IsValidPhoneNumber(tPhoneNumber) {
    if (isNaN(tPhoneNumber)) {
        return "Enter only numbers, without any additional characters";
    }
    else if ((tPhoneNumber.length < 10) || (tPhoneNumber.length > 15)) {
        return "Phone number must be Between 10 to 15 digits";
    }
    else if (parseFloat(tPhoneNumber) == 0) {
        return "Enter valid phone number";
    }
    else {
        return "";
    }
}

function IsValidText(tInputValue) {
    let letters = /^[A-Za-z ]+$/;
    return tInputValue.match(letters);
}

function IsValidPasssword(tPassword) {
    if (!tPassword) {
        return "Password is required";
    }
    else if (tPassword.length < 8) {
        return "Password length must be at least 8 characters";
    }
    else if (!passwordExpression.test(tPassword)) {
        return "Password must contain at least one uppercase and one lowercase and one numeric digit and one special charcater";
    }
    else {
        return "";
    }
}

function isValidNumber(inputData) {
    let numberData = 0;
    try {
        numberData = parseInt(inputData);

        if (isNaN(numberData)) {
            return false;
        }
        else {
            return true;
        }
    } catch (e) {
        return false;
    }
}

function isValidMark(inputData) {
    let markValue = 0;
    if (isValidNumber(inputData)) {
        markValue = parseInt(inputData);
        if (markValue > 100 || markValue < 0) {
            return false;
        }
        else {
            return true;
        }
    }
    else {
        return false;
    }
}
//#endregion

//#region Loaders
function showLoader() {
    $('.spinner-center').show();
}

function hideLoader() {
    $('.spinner-center').hide();
}
//#endregion

//#region Other methods
function IsPressEnter(e, controlId) {
    let key = (e.which) ? e.which : e.keyCode;

    if (key == 13) {
        $("#" + controlId).click();
    }

    return true;
}

async function callAjax(method, apiUrl, inputData, callBack, loaderRequire = true) {
    if (loaderRequire) {
        showLoader();
    }

    apiUrl = baseURLPath + apiUrl;

    $.ajax({
        type: method,
        data: inputData,
        url: apiUrl,
        contentType: "application/json",
        async: true,
        headers: { 'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val() },
        success: function (result) {
            hideLoader();
            callBack(result);
        },
        error: function (result) {
            hideLoader();
            if (result && result.responseJSON && result.responseJSON.status === 2) {
                displayUnauthorized();
            }
        }
    });

}
function displayUnauthorized() {
    showSwalPopup("Status", "Unauthorized User", "error");
    logOut();
}

function logOut() {
    callAjax("GET", "/logout", null, function (result) {
        if (result.success === true) {
            window.location.href = baseURLPath + "/login";
        }
    });
}
//#endregion

//#region Swal popup
function showConfirmationPopup(title, message, type, confirmurl) {
    swal({
        title: title,
        text: message,
        icon: type,
        confirmButtonText: 'Ok',
        showConfirmButton: true
    }).then((isConfirm) => {
        if (isConfirm) {
            window.location.href = confirmurl;
        }
    });
}

function showSwalPopup(title, message, type) {
    swal({
        title: title,
        text: message,
        icon: type
    });
}

//#endregion

//#region Sidebar menu related codes
function checkWindowSize() {
    let windowWidth = window.innerWidth || document.documentElement.clientWidth || document.body.clientWidth;

    if (windowWidth >= 767) {
        sideBarClose();
        sideBarOpen();
    } else {
        sideBarOpen();
        sideBarClose();
    }
}
function sideBarOpen() {
    document.getElementById("mySidebar").style.width = "250px";
    document.getElementById("main").style.marginLeft = "250px";
    document.getElementById("mySidebar").style.display = "block";
    document.getElementById("mySidebar").classList.remove("sidemenu");
    document.getElementById("openNav").style.display = 'none';

}
function sideBarClose() {
    document.getElementById("main").style.marginLeft = "80px";
    document.getElementById("mySidebar").style.width = "80px";
    document.getElementById("mySidebar").classList.add("sidemenu");
    document.getElementById("openNav").style.display = 'block';
}

let mainControlId = $("#main").attr("id");
if (mainControlId != undefined) {
    window.onload = checkWindowSize;
    window.onresize = checkWindowSize;
}
//#endregion


//#region Load tinyControl
function initializeTinyMce(controlId) {
    tinymce.init({

        forced_root_block: "div",

        selector: '#' + controlId, branding: false,

        height: 30,

        theme: 'modern',

        plugins: [

            'advlist autolink lists link image charmap print preview hr anchor pagebreak',

            'searchreplace wordcount visualblocks visualchars code fullscreen',

            'insertdatetime media nonbreaking save table contextmenu directionality',

            'emoticons template paste textcolor colorpicker textpattern imagetools codesample toc'

        ],

        menubar: false,

        toolbar1: 'undo redo toc | insert | bold italic underline strikethrough superscript subscript | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link',

        toolbar2: 'styleselect fontselect fontsizeselect | forecolor backcolor | print preview media | emoticons | codesample code imageupload',

        fontsize_formats: "8pt 10pt 11pt 12pt 14pt 18pt 24pt 36pt",

        image_advtab: true,

        convert_urls: false,

        link_context_toolbar: true,

        // content_css: "/TinymceDefault.css",

        setup: function (ed) {

            ed.on('init', function (ed) {

                var arr = [];

                var buttonID = ''

                $.each(ed.target.theme.panel.rootControl.controlIdLookup, function (k, v) {

                    arr.push(v)


                });

                var filterArr = $(arr).filter(function (index, item) {

                    return item._aria.label == 'Source code';

                })

                if (filterArr.length > 0) {

                    buttonID = filterArr[0]._id;

                }

                //ed.target.editorCommands.execCommand("fontName", false, "Arial");

                //ed.target.editorCommands.execCommand("fontSize", false, "10pt");

            });

            ed.on('change', function (ed) {

                tinymce.triggerSave();

            });

            ed.on('focus', function (e) {

                e.preventDefault();

            });

        },

        //content_css: ['https://fonts.googleapis.com/css?family=Lato|Montserrat|Open+Sans|Oswald|Raleway|Roboto&display=swap'],

        //font_formats: 'Arial=arial,helvetica,sans-serif;Courier New=courier new,courier,monospace;Montserrat=Montserrat,sans-serif;Roboto=Roboto, sans-serif;Oswald=Oswald, sans-serif;Raleway=Raleway, sans-serif' +

        font_formats: "Andale Mono=andale mono,times;" +

            "Arial=arial,helvetica,sans-serif;" +

            "Arial Black=arial black,avant garde;" +

            "Book Antiqua=book antiqua,palatino;" +

            "Comic Sans MS=comic sans ms,sans-serif;" +

            "Courier New=courier new,courier;" +

            "Georgia=georgia,palatino;" +

            "Helvetica=helvetica;" +

            "Impact=impact,chicago;" +

            "Montserrat=Montserrat,sans-serif;" +

            "Symbol=symbol;" +

            "Tahoma=tahoma,arial,helvetica,sans-serif;" +

            "Terminal=terminal,monaco;" +

            "Times New Roman=times new roman,times;" +

            "Trebuchet MS=trebuchet ms,geneva;" +

            "Verdana=verdana,geneva;" +

            "Webdings=webdings;" +

            "Wingdings=wingdings,zapf dingbats",

    });
}
//#endregion

//#region pagination codes
let perPageItemSize = 10;
function loadPagerList(totalRecords, currentPageNo, callbackFunction, perPageSize) {
    if (perPageSize == undefined) {
        perPageSize = perPageItemSize
    }
    $("#divPagerList").pagination({
        items: totalRecords,
        itemsOnPage: perPageSize,
        cssStyle: "light-theme",
        onPageClick: function (selectedPageNo) {
            if (callbackFunction != null) {
                callbackFunction(selectedPageNo);
            }
        },
        currentPage: currentPageNo
    });

    if (totalRecords > perPageSize) {
        $("#divPagerList").show();
    }
    else {
        $("#divPagerList").hide();
    }
}
//#endregion


function popupDisplay(modealName, isHide, closeCallBack) {
    if (isHide) {
        $("#" + modealName).modal('hide');

        if (closeCallBack != null && closeCallBack != undefined) {
            closeCallBack();
        }
    }
    else {
        $("#" + modealName).modal('show');
    }
}

//#region Initial list page setting
function initializeDataTable(listControlId, callBackFunction) {
    ajaxLoad = true;

    //$('#' + listControlId).dataTable({
    //    serverSide: true,
    //    ajax: function (new_response, callback, settings) {
    //        if (!ajaxLoad) {
    //            let current_pageNo = (new_response.start / new_response.length) + 1;
    //            currentSortBy = new_response.columns[new_response.order[0].column].data;
    //            currentSortOrder = new_response.order[0].dir;
    //            currentSearchKey = new_response.search.value;
    //            if (callBackFunction != null) {
    //                callBackFunction(current_pageNo);
    //            }
    //        }

    //        ajaxLoad = false;
    //    },
    //    paging: true,
    //    sort: false
    //});

    $("input[type='search']").val(currentSearchKey);
    $("input[type='search']").off();
    $("input[type='search']").on("keyup", function (e) {
        currentSearchKey = $(this).val();
        if (e.which == 13) {
            if (callBackFunction != null) {
                callBackFunction(1);
            }
        }
    });
}
//#endregion

//#region multiselect choice configurations
function initializeMultiChoiceDropdown(controlId) {
    let multipleCancelButton = new Choices('#' + controlId, {
        removeItemButton: true,
        maxItemCount: 5,
        searchResultLimit: 5,
        renderChoiceLimit: 5
    });
}
//#endregion

function getGuiId() {
    function _p8(s) {
        let p = (Math.random().toString(16) + "000000000").substr(2, 8);
        return s ? "-" + p.substr(0, 4) + "-" + p.substr(4, 4) : p;
    }
    return _p8() + _p8(true) + _p8(true) + _p8();
}


function setDisplayPerPage(callbackFilterList) {
    if (callbackFilterList != null) {
        perPageItemSize = parseInt($("#displayRecordsPerPage").val());
        callbackFilterList();
    }
}

function printPage(controlId) {
    let printContent = document.getElementById(controlId);
    let WinPrint = window.open('', '', 'width=900,height=650');
    WinPrint.document.write(printContent.innerHTML);
    WinPrint.document.close();
    WinPrint.focus();
    WinPrint.print();
    WinPrint.onafterprint = WinPrint.close;
}

function ConvertTime12HoursFormat(value) {
    if (/^\d{2}:\d{2}$/.test(value)) {
        let parts = value.split(":");
        let hours = parseInt(parts[0], 10);
        let minutes = parts[1];

        // Convert hours to 12-hour format
        let suffix = hours >= 12 ? "PM" : "AM";
        hours = hours % 12;
        hours = hours ? hours : 12; // Handle midnight (0:00) as 12:00 AM
        hours = hours < 10 ? "0" + hours : hours;

        // Update the input value with the converted time
        return hours + ":" + minutes + " " + suffix;
    }
    else {
        return value;
    }
}

function disableManualInput(controlId) {
    const dateInput = $("#" + controlId);

    dateInput.on("keydown", function (event) {
        event.preventDefault();
    });
}


function emailTemplatePreview(TemplateId) {
    let domainPath = window.location.protocol + "//" + window.location.hostname;
    if (window.location.port) {
        domainPath += ":" + window.location.port;
    }
    var url = domainPath + "/emailtemplate/view?Id=" + TemplateId + "&Isedit=" + true
    window.open(url, '_blank').focus();
}

function isRichTextEditorBlank(editorContent) {
    let tempElement = document.createElement('div');
    tempElement.innerHTML = editorContent;

    tempElement.querySelectorAll('div:empty, div:empty *').forEach(el => el.remove());
    tempElement.querySelectorAll('br').forEach(el => el.remove());

    let cleanedContent = tempElement.textContent.trim();

    return cleanedContent.length === 0;
}

function RedirectUrl(url) {
    window.top.location.href = baseURLPath+url;
}

function dropdown(data, id) {
    let c = 0;
    const newWhitelist = data.map((el) => ({
        id: c++,
        value: el,
    }));

    initializeTagify(id, null, newWhitelist, true, null, true, null);
}

function binddropdown(data, id) {
    let c = 0;
    const newWhitelist = data.map((el) => ({
        id: c++,
        value: el,
    }));

    initializeTagify(id, null, null, true, null, true, newWhitelist);
}
