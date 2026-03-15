function initializeTagify(controlId, callback, itemList, showItemByDefault, ajaxUrl, isSingleSelect, selectedList) {
    let user = document.querySelector("textarea[id='" + controlId + "']");

    let dataList = [];
    if (itemList != null) {
        dataList = itemList;
    }

    let tagifyOptions = {
        whitelist: dataList,
        // enforceWhitelist:true
        dropdown: {
            maxItems: 20,
            classname: "tags-look",
            enabled: 0,
            closeOnSelect: false
        }
    };

    if (showItemByDefault) {
        tagifyOptions["dropdown"] =
        {
            maxItems: 20,           // <- mixumum allowed rendered suggestions
            classname: "tags-look", // <- custom classname for this dropdown, so it could be targeted
            enabled: 0,             // <- show suggestions on focus
            closeOnSelect: false    // <- do not hide the suggestions dropdown once an item has been selected
        };
    }

    if (isSingleSelect) {
        tagifyOptions["mode"] = "select";
    }

    let currentTagifyElement = new Tagify(user, tagifyOptions);
    if (!window.tagifyInstances) window.tagifyInstances = {};
    window.tagifyInstances[controlId] = currentTagifyElement;

    currentTagifyElement.controlId = controlId;
    currentTagifyElement.isSingleSelect = isSingleSelect;

    if (ajaxUrl != null) {
        currentTagifyElement.on('input', onUserInput);
    }

    currentTagifyElement.on('add', onItemSelected);
    currentTagifyElement.on('remove', onItemRemoved);
    
    if (selectedList != null) {
        currentTagifyElement.addTags(selectedList);
    }
    function onUserInput(e) {
        e.stopPropagation();
        e.preventDefault();
        currentTagifyElement.whitelist = null // reset the whitelist
        currentTagifyElement.loading(true).dropdown.hide();

        let inputparams = {
            Searchkey: e.detail.value
        };

        callAjax("GET", ajaxUrl, inputparams, function (response) {
            if (response.status === 2) {
                displayUnauthorized();
            }
            else if (response.status === 1) {
                let tagifyresponse = response.data;
                if (tagifyresponse != null) {
                    const newWhitelist = tagifyresponse.map(el => {
                        return {
                            id: el.id,
                            value: getItemValue(ajaxUrl,el)
                        }
                    });

                    currentTagifyElement.whitelist = newWhitelist;
                    currentTagifyElement.loading(false).dropdown.show(inputparams.Searchkey);
                }
            }
        }, false);
    }

    function getItemValue(url, element) {
        if (url === "/allclientcompany") {
            return element.clientCompanyName;
        }
        
        else {
            return element.fullName;
        }
    }
    function onItemSelected(e) {
        e.stopPropagation();
        e.preventDefault();
        
        if (currentTagifyElement.isSingleSelect) {
            $("#" + currentTagifyElement.controlId).attr("selecteditems",'')
        }
        setSelectedTagifyItems(e.detail.data, false, currentTagifyElement.controlId);

        if (callback != undefined) {
            callback(e.detail.data, false, currentTagifyElement.controlId);
        }

        if (currentTagifyElement.isSingleSelect) {
            currentTagifyElement.dropdown.hide();
        }
    }

    function onItemRemoved(e) {
        e.stopPropagation();
        e.preventDefault();
        setSelectedTagifyItems(e.detail.data, true, currentTagifyElement.controlId);

        if (callback != undefined) {
            callback(e.detail.data, true, currentTagifyElement.controlId);
        }        
    }

    return currentTagifyElement;
}

function getSelectedTagifyItems(controlId, selectedType, returnValue) {
    let result = [];
    let selectedData = $("#" + controlId).attr("selecteditems");

    if (selectedData != "") {
        selectedData = JSON.parse(selectedData);
    }
    else {
        selectedData = [];
    }

    if (selectedType == "list") {
        result = selectedData;
    }
    else if (selectedType == "single") {
        if (selectedData.length > 0) {
            result = returnValue == "id" ? selectedData[0].id : selectedData[0].value;
        }
        else {
            result = "";
        }
    }
    else if (selectedType == "singlejsondata") {
        result = selectedData[0];
    }
    else if (selectedType == "singlejsonstring") {
        result = JSON.stringify(selectedData[0]);
    }
    return result;
}

function setSelectedTagifyItems(selectedItem, isRemove, controlId) {
    let selectedData = $("#" + controlId).attr("selecteditems");

    let selectedJson = [];
    try {
        if (selectedData != "") {
            selectedJson = JSON.parse(selectedData);
        }
    } catch (e) {
        console.log("setSelectedTagifyItems json parser err", e);
    }

    if (isRemove) {
        let findIndex = selectedJson.findIndex(t => t.id == selectedItem.id);
        if (findIndex > -1) {
            selectedJson.splice(findIndex, 1);
        }
    }
    else {
        if (selectedItem.id != undefined) {
            let item = {
                id: selectedItem.id,
                value: selectedItem.value
            };

            if (selectedItem.data != undefined) {
                item["data"] = selectedItem.data;
            }

            selectedJson.push(item);
        }
    }

    $("#" + controlId).attr("selecteditems", JSON.stringify(selectedJson));
}
function disableTagifyField(controlId) {
    const instance = window.tagifyInstances?.[controlId];
    if (!instance) return;

    // Make Tagify readonly
    instance.setReadonly(true);

    // Prevent dropdown and input typing
    const input = instance.DOM.input;
    if (input) {
        input.disabled = true;
        input.readOnly = true;
    }

    // Visually gray out
    $(instance.DOM.scope).addClass("bg-gray-100 opacity-80 cursor-not-allowed");

    // Remove remove-buttons so tags can’t be deleted
    $(instance.DOM.scope).find('.tagify__tag__removeBtn').remove();

    // Stop dropdown from opening
    instance.off('dropdown:show');
    instance.dropdown.hide();
}

function enableTagifyField(controlId) {
    const instance = window.tagifyInstances?.[controlId];
    if (!instance) return;

    instance.setReadonly(false);

    const input = instance.DOM.input;
    if (input) {
        input.disabled = false;
        input.readOnly = false;
    }

    $(instance.DOM.scope).removeClass("bg-gray-100 opacity-80 cursor-not-allowed");
}