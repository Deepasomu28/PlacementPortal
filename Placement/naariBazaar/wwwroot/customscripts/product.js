(function () {
    var productImageData = { UniqueFileName: "" };
    let currentFilterBy = "";
    let currentSearchKey = "";
    let currentSortBy = "";
    let currentSortOrder = "";
    let perPageItemSize = 10;

    function initializeProductDataTable() {
        const search = $("#searchInput").val() ? $("#searchInput").val().trim() : "";
        const status = $("#ddnFilterStatus").val() || "";
        const category = $("#ddnFilterCategory").val() || "";

        currentSearchKey = search;
        currentFilterBy = status || category;

        filterProductList(1);

        // $("#searchInput").val(currentSearchKey);


        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleProductSearch();
                e.preventDefault();
            }
        });

        $(".sortable").off("click").on("click", function () {
            const column = $(this).data("column");
            const icon = $(this).find("i");
            if (currentSortBy === column) {
                currentSortOrder = currentSortOrder === "asc" ? "desc" : "asc";
            } else {
                currentSortBy = column;
                currentSortOrder = "asc";
            }
            $(".sortable i").removeClass("fa-sort-up fa-sort-down").addClass("fa-sort");


            if (currentSortOrder === "asc") {
                icon.removeClass("fa-sort fa-sort-down").addClass("fa-sort-up");
            } else {
                icon.removeClass("fa-sort fa-sort-up").addClass("fa-sort-down");
            }

            filterProductList(1);
        });
        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            sessionStorage.setItem("product_searchKey", val);
            $("#clearSearchBtn").toggleClass("hidden", val === "");

            if (val === "") {
                filterProductList(1); // trigger refresh on clear
            }
        });

        // ❌ Clear search
        $("#clearSearchBtn").off("click").on("click", function () {
            $("#searchInput").val("");
            $(this).addClass("hidden");
            currentSearchKey = "";
            sessionStorage.removeItem("product_searchKey");
            filterProductList(1);
        });

        // 📅 Status & Product filter
        $("#ddnFilterCategory, #ddnFilterStatus").off("change").on("change", function () {
            const status = $("#ddnFilterStatus").val();
            const filtercategory = $("#ddnFilterCategory").val();
            sessionStorage.setItem("product_status", status);
            sessionStorage.setItem("product_filtercategory", filtercategory);
            filterProductList(1);
        });
    }
    function handleProductSearch() {
        currentSearchKey = $("#searchInput").val().trim();
        sessionStorage.setItem("product_searchKey", currentSearchKey);
        filterProductList(1);
    }

    function filterProductList(PageNo) {
        let pageinfo = "";
        let token = ""; // You can fill token if needed
        const selectedStatus = $("#ddnFilterStatus").val();
        const selectedcategory = $("#ddnFilterCategory").val();
        let filterObj = {};
        if (selectedStatus && selectedStatus !== "") filterObj.Status = selectedStatus;
        if (selectedcategory && selectedcategory !== "") filterObj.Category = selectedcategory;

        const type = JSON.stringify(filterObj);
        pageinfo += "&token=" + token;
        pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey || "");
        pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy || "");
        pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder || "");
        pageinfo += "&pageNo=" + PageNo;
        pageinfo += "&PageSize=" + perPageItemSize;
        pageinfo += "&type=" + type;

        callAjax("GET", "/product/filterlist?" + pageinfo, null, function (result) {
            $("#tblPageList").html(result.data || "");
            loadPagerList(result.totalCount || 0, PageNo, filterProductList);
        });
    }

    function Deleteproduct(Id) {
        if (!Id) return;

        Swal.fire({
            title: "Are you sure you want to delete the selected item?",
            showCancelButton: true,
            confirmButtonText: "Yes",
            cancelButtonText: "No"
        }).then((result) => {
            if (result.isConfirmed) {
                callAjax("POST", "/product/delete", JSON.stringify({ Id: Id }), function (result) {
                    if (result.status) {
                        Swal.fire({
                            icon: "success",
                            title: "Deleted Successfully",
                            showConfirmButton: false,
                            timer: 1800
                        }).then(function () {
                            filterProductList(1);
                        });
                    } else {
                        Swal.fire("Error", result.message || "Delete failed", "error");
                    }
                }, true);
            } else {
                Swal.fire("Cancelled", "Your data is safe :)", "info");
            }
        });
    }

    function productsave(validationField, errorField, event, Id) {
        if (event && event.preventDefault) event.preventDefault();

        const inputRequest = {
            Id: Id,
            BrandName: $.trim($("#txtBrandName").val()),
            CombinationName: $.trim($("#txtCombinationName").val()),
            TherapeuticArea: $.trim($("#txtTherapeuticArea").val()),
            SKU: $.trim($("#txtSKU").val()),
            DosageForm: $.trim($("#ddnDosageForm").val()),
            Strength: $.trim($("#txtStrength").val()),
            LowStockAlertThreshold: parseInt($("#txtLowStockAlertThreshold").val()) || 0,
            Status: $.trim($("#ddnStatus").val()),
            Description: $.trim($("#txtDescription").val()),
            ProductImageData: productImageData || { UniqueFileName: "" }
        };

        const therapeuticArea = $("#txtTherapeuticArea").val().trim();
        if (!/^[a-zA-Z\s]+$/.test(therapeuticArea))
        {
            $("#txtTherapeuticArea").next(".error-messages").text(" Please Enter Therapeutic Area").show();
            return false;
        } else {
            $("#txtTherapeuticArea").next(".error-messages").hide();
        }

        const message = Id > 0 ? "Product Updated Successfully" : "Product Saved Successfully";

        isValid = validateAllFields(validationField, errorField);
        if (inputRequest.Status === "" || inputRequest.Status === undefined) {
            $("#divstatus").show();
            isValid = false;
        } else {
            $("#divstatus").hide();
        }
        if (inputRequest.DosageForm === "" || inputRequest.DosageForm === undefined) {
            $("#divdosageform").show();
            isValid = false;
        } else {
            $("#divdosageform").hide();
        }


        const strengthValue = $.trim($("#txtStrength").val());
        const strengthRegex = /^\d+(\.\d+)?\s+(l|ml|g|mg|mcg)$/i;
        const strengthRegexCheck = /^\d+(\.\d+)?\s*(l|ml|g|mg|mcg)$/i;
        if (!strengthRegexCheck.test(strengthValue)) {
            showFieldError(
                "#txtStrength",
                "Please enter strength with unit (e.g., 200mg, 500g, 5ml)"
            );
            return false;
        }

        if (isValid) {
            callAjax("POST", "/product/update", JSON.stringify(inputRequest), function (result) {
                if (result.status) {
                    Swal.fire({
                        icon: "success",
                        title: message,
                        showConfirmButton: false,
                        timer: 1800
                    }).then(function () {
                        window.location.href = baseURLPath + "/product/list";
                    });
                } else {
                    if (result.field) {
                        showFieldError("#txt" + result.field, result.message);
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: result.message || "Something went wrong",
                            showConfirmButton: false,
                            timer: 1800
                        });
                    }
                }
            }, true);
        }
    }

    function getQueryParam(name) {
        const params = new URLSearchParams(window.location.search);
        return params.get(name);
    }
    function onClearSearch() {
        $("#searchInput").val("");               // clear textbox
        $("#clearSearchBtn").addClass("hidden"); // hide X
        currentSearchKey = "";                   // reset JS state
        sessionStorage.removeItem("product_searchKey");
        filterProductList(1);                      // refresh list with empty search
    }
    $(document).ready(function () {
        // Restrict Therapeutic Area to letters and spaces only (Delegated Event)
        $(document).on("input", "#txtTherapeuticArea", function () {
            var node = $(this);
            node.val(node.val().replace(/[^a-zA-Z\s]/g, ''));
        });

        if ($("#tblPageList").length === 0) {
            return;
        }

        currentSortBy = $("#sortBy").val() || "";
        currentSortOrder = $("#sortOrder").val() || "";
        currentSearchKey = $("#searchInput").val().trim() || "";

        $("#SearchFields, #searchButton").off("click").on("click", handleProductSearch);

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            $("#clearSearchBtn").toggleClass("hidden", val === "");
        });

        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleProductSearch();
                e.preventDefault();
            }
        });


        $("#clearSearchBtn").off("click").on("click", onClearSearch);

        $("#ddnFilterCategory, #ddnFilterStatus").off("change").on("change", function () {
            const selectedStatus = $("#ddnFilterStatus").val();
            const selectedcategory = $("#ddnFilterCategory").val();
            sessionStorage.setItem("product_status", selectedStatus);
            sessionStorage.setItem("product_filtercategory", selectedcategory);
            filterProductList(1);
            //$(this).addClass("hidden");

        });
        if ($("#searchInput").val().trim() !== "") {
            $("#clearSearchBtn").removeClass("hidden");
        }

        const from = getQueryParam("from");

        if (from === "detail") {
            // Coming back from detail -> apply saved filters
            const savedSearch = sessionStorage.getItem("product_searchKey") || "";
            const savedStatus = sessionStorage.getItem("product_status") || "";
            const savedfiltercategory = sessionStorage.getItem("product_filtercategory") || "";

            $("#searchInput").val(savedSearch);
            $("#ddnFilterStatus").val(savedStatus);
            $("#ddnFilterCategory").val(savedfiltercategory);

            currentSearchKey = savedSearch;

            $("#clearSearchBtn").toggleClass("hidden", savedSearch === "");

            initializeProductDataTable();
        } else {
            initializeProductDataTable();
        }
    });

    function productimageUploadCallBack(uploadResult) {
        if (!uploadResult || uploadResult.length === 0) return;

        // Update global productImageData for saving
        productImageData = {
            DisplayFileName: uploadResult[0].DisplayFileName || uploadResult[0].displayFileName,
            FileType: uploadResult[0].FileType || uploadResult[0].fileType,
            UniqueFileName: uploadResult[0].UniqueFileName || uploadResult[0].uniqueFileName,
            FileUrl: uploadResult[0].FileUrl || uploadResult[0].fileUrl
        };


        // Optional: store as attribute
        $("#imgProductImage").attr("uploadeddata", JSON.stringify(productImageData));
    }

    function removeProductImage(fileName) {
        Swal.fire({
            title: "Are you sure you want to remove the ProductImage?",
            confirmButtonText: 'Yes',
            denyButtonText: 'No',
            showCancelButton: true,
            showConfirmButton: true
        }).then((result) => {
            if (result.isConfirmed) {

                // Remove uploaded preview div
                $("#divUploadproductimage").remove();

                // Reset file name text
                $("#fileName").text("No file chosen");

                // Clear file input
                $("#imgProductImage").val("");

                // Update uploadeddata attribute
                let removed = $("#imgProductImage").attr("uploadeddata");
                let removedData = removed ? JSON.parse(removed) : [];
                if (!Array.isArray(removedData)) {
                    removedData = [];
                }

                removedData.push(fileName);
                $("#imgProductImage").attr("uploadeddata", removedData.join(","));
            }
            else {
                Swal.fire('Cancelled', "Your data is safe :)", 'error');
            }
        });
    }
    function showFieldError(fieldSelector, message) {
        let errorDiv = $(fieldSelector).siblings(".error-messages");
        if (errorDiv.length) {
            errorDiv.text(message).removeClass("hidden").show();
        } else {
            Swal.fire("Error", message, "error");
        }
    }
    window.initializeProductDataTable = initializeProductDataTable;
    window.filterProductList = filterProductList;
    window.handleProductSearch = handleProductSearch;
    window.Deleteproduct = Deleteproduct;
    window.productsave = productsave;
    window.onClearSearch = onClearSearch;
    window.productimageUploadCallBack = productimageUploadCallBack;
    window.removeProductImage = removeProductImage;

})();

