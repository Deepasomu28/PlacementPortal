
function settingsave(validationField, errorField, event, Id) {
    if (event && event.preventDefault) event.preventDefault();

    const inputRequest = {
        Id: Id,
        CompanyName: $.trim($("#txtCompanyName").val()),
        ContactPersonName: $.trim($("#txtContactPersonName").val()),
        ContactEmail: $.trim($("#txtContactEmail").val()),
        ContactNo: $.trim($("#txtContactNumber").val()),
        SupportEmail: $.trim($("#txtSupportEmail").val()),
        SupportContactNo: $.trim($("#txtSupportContactNumber").val()),
        LogoData: logoData?.UniqueFileName ? logoData : { UniqueFileName: "" },
        AddressLine1: $.trim($("#txtAddressLine1").val()),
        AddressLine2: $.trim($("#txtAddressLine2").val()),
        City: $.trim($("#txtCity").val()),
        State: $.trim($("#ddnState").val()),
        Country: $.trim($("#ddnCountry").val()),
        ZipCode: $.trim($("#txtZipCode").val()),
        LicenseNumber: $.trim($("#txtLicenseNumber").val()),
        GSTNumber: $.trim($("#txtGSTNumber").val()),
        CurrencyType: $.trim($("#ddnCurrencyType").val()),
        LicenseImageData: licenseImageData?.UniqueFileName ? licenseImageData : { UniqueFileName: "" },
    };

    //const message = Id > 0 ? "Record Updated Successfully" : "New Record Saved Successfully";
    const message = "Record Updated Successfully";


    isValid = validateAllFields(validationField, errorField);

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!emailRegex.test(inputRequest.ContactEmail)) {
        Swal.fire({
            icon: "error",
            title: "Invalid Contact Email",
            text: "Please enter a valid contact email."
        });
        isValid = false;
    }

    if (!emailRegex.test(inputRequest.SupportEmail)) {
        Swal.fire({
            icon: "error",
            title: "Invalid Support Email",
            text: "Please enter a valid support email."
        });
        isValid = false;
    }

    if (inputRequest.State === "" || inputRequest.State === undefined) {
        $("#divstate").show();
        isValid = false;
    } else {
        $("#divstate").hide();
    }
    if (inputRequest.Country === "" || inputRequest.Country === undefined) {
        $("#divcountry").show();
        isValid = false;
    } else {
        $("#divcountry").hide();
    }


    const contactPersonName = $("#txtContactPersonName").val().trim();
    if (!/^[a-zA-Z\s]+$/.test(contactPersonName))
    {
        $("#txtContactPersonName").next(".error-messages").text(" Please Enter Contact Person Name").show();
        isValid = false;
    } else
    {
        $("#txtContactPersonName").next(".error-messages").hide();
    }

    const city = $("#txtCity").val().trim();
    if (!/^[a-zA-Z\s]+$/.test(city))
    {
        $("#txtCity").next(".error-messages").text(" Please Enter City").show();
        isValid = false;
    } else {
        $("#txtCity").next(".error-messages").hide();
    }

    const phoneRegex = /^\d{10}$/;

    let contactNumber = inputRequest.ContactNo.replace(/\D/g, '');
    if (!contactNumber) {
        $("#txtContactNumber").siblings(".error-messages").show().text("Please enter contact number.");
        isValid = false;
    } else if (!phoneRegex.test(contactNumber)) {
        $("#txtContactNumber").siblings(".error-messages").show().text("Contact number must be exactly 10 digits.");
        isValid = false;
    } else {
        $("#txtContactNumber").siblings(".error-messages").hide();
    }

    let supportNumber = inputRequest.SupportContactNo.replace(/\D/g, '');
    if (!supportNumber) {
        $("#txtSupportContactNumber").siblings(".error-messages").show().text("Please enter support contact number.");
        isValid = false;
    } else if (!phoneRegex.test(supportNumber)) {
        $("#txtSupportContactNumber").siblings(".error-messages").show().text("Support contact number must be exactly 10 digits.");
        isValid = false;
    } else {
        $("#txtSupportContactNumber").siblings(".error-messages").hide();
    }



    if (isValid) {
        callAjax("POST", "/setting/update", JSON.stringify(inputRequest), function (result) {
            if (result.status) {
                Swal.fire({
                    icon: "success",
                    title: message,
                    showConfirmButton: false,
                    timer: 1800
                }).then(function () {
                    window.location.href = baseURLPath + "/settings";
                });
            } else {
                Swal.fire({
                    icon: "error",
                    title: result.message || "Something went wrong",
                    showConfirmButton: false,
                    timer: 1800
                });
            }
        }, true);
    }
}

function logoUploadCallBack(uploadResult) {
    if (!uploadResult || uploadResult.length === 0) return;

    // Update global logoData for saving
    logoData = {
        DisplayFileName: uploadResult[0].DisplayFileName || uploadResult[0].displayFileName,
        FileType: uploadResult[0].FileType || uploadResult[0].fileType,
        UniqueFileName: uploadResult[0].UniqueFileName || uploadResult[0].uniqueFileName,
        FileUrl: uploadResult[0].FileUrl || uploadResult[0].fileUrl
    };


    // Optional: store as attribute
    $("#imgLogo").attr("uploadeddata", JSON.stringify(logoData));
}

function removeLogo(fileName) {
    Swal.fire({
        title: "Are you sure you want to remove the Logo?",
        confirmButtonText: 'Yes',
        denyButtonText: 'No',
        showCancelButton: true,
        showConfirmButton: true
    }).then((result) => {
        if (result.isConfirmed) {

            // Clear the global logo object
            logoData = { UniqueFileName: "" };

            // Remove preview and reset UI
            $("#divUploadlogo").remove();
            $("#imgLogo").val("");
            $("#fileName").text("No file chosen");

            // Update uploadeddata attribute
            $("#imgLogo").attr("uploadeddata", JSON.stringify(logoData));

            Swal.fire({
                icon: "success",
                title: "Logo removed",
                showConfirmButton: false,
                timer: 1000
            });
        }
        else {
            Swal.fire('Cancelled', "Your data is safe :)", 'error');
        }
    });
}


function LicenseImageUploadCallBack(uploadResult) {
    if (!uploadResult || uploadResult.length === 0) return;

    // Update global logoData for saving
    licenseImageData = {
        DisplayFileName: uploadResult[0].DisplayFileName || uploadResult[0].displayFileName,
        FileType: uploadResult[0].FileType || uploadResult[0].fileType,
        UniqueFileName: uploadResult[0].UniqueFileName || uploadResult[0].uniqueFileName,
        FileUrl: uploadResult[0].FileUrl || uploadResult[0].fileUrl
    };


    // Optional: store as attribute
    $("#imgLicenseImage").attr("uploadeddata", JSON.stringify(licenseImageData));
}

function removeLicenseImage(fileName) {
    Swal.fire({
        title: "Are you sure you want to remove the license?",
        confirmButtonText: 'Yes',
        denyButtonText: 'No',
        showCancelButton: true,
        showConfirmButton: true
    }).then((result) => {
        if (result.isConfirmed) {

            //  1. Clear the global JS object
            licenseImageData = { UniqueFileName: "" };

            //  2. Remove uploaded preview from UI
            $("#divUploadlicenseimage").remove();

            //  3. Reset file input & file name display
            $("#imgLicenseImage").val("");
            $("#licenseFileName").text("No file chosen");

            //  4. Reset uploadeddata attribute for safety
            $("#imgLicenseImage").attr("uploadeddata", JSON.stringify(licenseImageData));

            Swal.fire({
                icon: "success",
                title: "License image removed",
                showConfirmButton: false,
                timer: 1000
            });
        }
        else {
            Swal.fire('Cancelled', "Your data is safe :)", 'error');
        }
    });
}



