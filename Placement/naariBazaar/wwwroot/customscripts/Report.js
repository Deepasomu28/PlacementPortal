function GenarateReport(validationField, errorField, event) {
    if (event && event.preventDefault) event.preventDefault();

    let isValid = true;
    const inputRequest = {
        ReportType: $.trim($("#ddlreportType").val()),
        DateRangeType: $.trim($("#ddldateRange").val()),
        FromDate: $("#txtstartDate").val() ? new Date($("#txtstartDate").val()).toISOString() : null,
        ToDate: $("#txtendDate").val() ? new Date($("#txtendDate").val()).toISOString() : null,
        ActionType: $.trim($("#ddlAction").val())
    };

    if (inputRequest.DateRangeType === "custom") {
        isValid = validateAllFields(validationField, errorField);
    }

    if (!inputRequest.ReportType) { $("#divreporttype").show(); isValid = false; } else $("#divreporttype").hide();
    if (!inputRequest.DateRangeType) { $("#divdateRange").show(); isValid = false; } else $("#divdateRange").hide();
    if (!inputRequest.ActionType) { $("#divAction").show(); isValid = false; } else $("#divAction").hide();

    if (!isValid) return;
    console.log("baseURLPath", baseURLPath);

    if (inputRequest.ActionType === "View") {
        callAjax("POST", "/report/reportpreview", JSON.stringify(inputRequest), function (response) {
            if (response.redirectUrl) {
                window.location.href = response.redirectUrl;
            }
        }, false);
    }

    else if (inputRequest.ActionType === "Download") {

        Swal.fire({
            title: "Preparing Report",
            text: "Please wait while generating your Excel file...",
            icon: "info",
            allowOutsideClick: false,
            showConfirmButton: false,
            didOpen: () => Swal.showLoading()
        });

        $.ajax({
            type: "POST",
            url: baseURLPath + "/report/reportpreview",
            data: JSON.stringify(inputRequest),
            contentType: "application/json",

            dataType: "binary", // or omit dataType completely
            xhrFields: { responseType: 'blob' },

            success: function (response, status, xhr) {

                let contentType = xhr.getResponseHeader("content-type");
                console.log("contentType from server:", contentType);

                // 🔸 JSON Response (No Data)

                if (contentType && contentType.indexOf("application/json") !== -1) {
                    const reader = new FileReader();
                    reader.onload = function () {
                        Swal.close();
                        const json = JSON.parse(reader.result);

                        Swal.fire({
                            icon: json.success === false ? "warning" : "info",
                            title: json.title || "No Data",
                            text: json.message || "No data available for download"
                        });
                    };
                    reader.readAsText(response);

                    return;
                }
                // Handle file download
                let blob = new Blob([response], { type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" });
                let disposition = xhr.getResponseHeader("content-disposition");
                let fileName = getFileNameFromDisposition(disposition) || "Report.xlsx";

                let link = document.createElement("a");
                link.href = window.URL.createObjectURL(blob);
                link.download = fileName;
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);

                Swal.close();
                Swal.fire({
                    icon: "success",
                    title: "Downloaded Successfully",
                    text: "Your Excel report is ready.",
                    timer: 2500,
                    showConfirmButton: false
                });
            },
            error: function (xhr, status, errorThrown) {
                Swal.close();

                console.error("AJAX Error (raw):", {
                    status: xhr.status,
                    statusText: xhr.statusText,
                    responseType: xhr.responseType,
                    response: xhr.response,
                    responseText: xhr.responseText,
                    errorThrown: errorThrown
                });

                const msg =
                    xhr.responseText ||
                    (typeof xhr.response === "string" ? xhr.response : "") ||
                    errorThrown ||
                    "Failed to generate the report.";

                Swal.fire({
                    icon: "error",
                    title: "Error " + xhr.status,
                    text: msg
                });
            }
        });
    }
}


function getFileNameFromDisposition(header) {
    if (!header) return null;
    let utf = header.match(/filename\*=UTF-8''(.+)/);
    if (utf) return decodeURIComponent(utf[1]);
    let normal = header.match(/filename="?([^\";]+)"?/);
    return normal ? normal[1] : null;
}