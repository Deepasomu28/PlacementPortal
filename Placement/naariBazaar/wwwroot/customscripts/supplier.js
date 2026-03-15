(function () {
    let currentFilterBy = "";
    let currentSearchKey = "";
    let currentSortBy = "";
    let currentSortOrder = "";
    let perPageItemSize = 10;

    function initializeSupplierDataTable() {
        ajaxLoad = true;

        const search = $("#searchInput").val() ? $("#searchInput").val().trim() : "";
        const status = $("#ddnFilterStatus").val() || "";

        currentSearchKey = search;
        currentFilterBy = status;

        filterSupplierList(1);

        // $("#searchInput").val(currentSearchKey);


        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleSupplierSearch();
                e.preventDefault();
            }
        });

        $("#ddnFilterStatus").off("change").on("change", function () {
            currentFilterBy = $(this).val();
            const status = $("#ddnFilterStatus").val();
            sessionStorage.setItem("supplier_status", status);
            filterSupplierList(1);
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

            filterSupplierList(1);
        });

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            sessionStorage.setItem("supplier_searchKey", val);
            $("#clearSearchBtn").toggleClass("hidden", val === "");

            if (val === "") {
                filterSupplierList(1); // trigger refresh on clear
            }
        });

        // ❌ Clear search
        $("#clearSearchBtn").off("click").on("click", function () {
            $("#searchInput").val("");
            $(this).addClass("hidden");
            currentSearchKey = "";
            sessionStorage.removeItem("supplier_searchKey");
            filterSupplierList(1);
        });

        // 📅 Status 
        $("#ddnFilterStatus").off("change").on("change", function () {
            const status = $("#ddnFilterStatus").val(); sessionStorage.setItem("supplier_status", status);
            filterSupplierList(1);
        });
    }

    function handleSupplierSearch() {
        currentSearchKey = $("#searchInput").val().trim();
        sessionStorage.setItem("supplier_searchKey", currentSearchKey);
        filterSupplierList(1);
    }

    function filterSupplierList(PageNo) {
        let pageinfo = "";
        let token = ""; // if token needed
        const selectedStatus = $("#ddnFilterStatus").val() || "";
        currentFilterBy = selectedStatus;


        pageinfo += "&token=" + token;
        pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey || "");
        pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy || "");
        pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder || "");
        pageinfo += "&filter=" + encodeURIComponent(currentFilterBy);
        pageinfo += "&pageNo=" + PageNo;
        pageinfo += "&PageSize=" + perPageItemSize;

        callAjax("GET", "/supplier/filterlist?" + pageinfo, null, function (result) {
            $("#tblPageList").html(result.data || "");
            loadPagerList(result.totalCount || 0, PageNo, filterSupplierList);
        });
    }

    function DeleteSupplier(Id) {
        if (!Id) return;

        Swal.fire({
            title: "Are you sure you want to delete the selected supplier?",
            showCancelButton: true,
            confirmButtonText: "Yes",
            cancelButtonText: "No"
        }).then((result) => {
            if (result.isConfirmed) {
                callAjax("POST", "/supplier/delete", JSON.stringify({ Id: Id }), function (result) {
                    if (result.status) {
                        Swal.fire({
                            icon: "success",
                            title: "Deleted Successfully",
                            showConfirmButton: false,
                            timer: 1800
                        }).then(function () {
                            filterSupplierList(1);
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

    function SupplierSave(validationField, errorField, event, Id) {
        if (event && event.preventDefault) event.preventDefault();

        const inputRequest = {
            Id: Id,
            CompanyName: $.trim($("#txtCompanyName").val()),
            ContactPerson: $.trim($("#txtContactPerson").val()),
            Email: $.trim($("#txtEmail").val()),
            PhoneNumber: $.trim($("#txtPhoneNumber").val()),
            AlternativePhoneNumber: $.trim($("#txtAlternativePhoneNumber").val()),
            AddressLine1: $.trim($("#txtAddressLine1").val()),
            AddressLine2: $.trim($("#txtAddressLine2").val()),
            City: $.trim($("#txtCity").val()),
            State: $.trim($("#ddnState").val()),
            Country: $.trim($("#ddnCountry").val()),
            ZipCode: $.trim($("#txtZipCode").val()),
            PaymentType: $.trim($("#ddnPaymentType").val()),
            Status: $.trim($("#ddnStatus").val())
        };

        const message = Id > 0 ? "Supplier Updated Successfully" : "Supplier Saved Successfully";

        isValid = validateAllFields(validationField, errorField);
        if (inputRequest.Status === "" || inputRequest.Status === undefined) {
            $("#divstatus").show();
            isValid = false;
        } else {
            $("#divstatus").hide();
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
        if (inputRequest.PaymentType === "" || inputRequest.PaymentType === undefined) {
            $("#divpaymenttype").show();
            isValid = false;
        } else {
            $("#divpaymenttype").hide();
        }

        const contactPerson = $("#txtContactPerson").val().trim();
        const contactErrorDiv = $("#txtContactPerson").nextAll(".error-messages").first();

        if (contactPerson === "")
        {
            contactErrorDiv.text("Please enter Contact Person Name").show();
            isValid = false;
        } else if (!/^[a-zA-Z\s]+$/.test(contactPerson))
        {
            contactErrorDiv.text("ContactPersonName should contain only letters").show();
            isValid = false;
        } else {
            contactErrorDiv.hide();
        }

        const city = $("#txtCity").val().trim();
        const cityErrorDiv = $("#txtCity").nextAll(".error-messages").first();

        if (city === "") {
            cityErrorDiv.text("Please enter City").show();
            isValid = false;
        } else if (!/^[a-zA-Z\s]+$/.test(city))
        {
            cityErrorDiv.text("City should contain only letters").show();
            isValid = false;
        } else {
            cityErrorDiv.hide();
        }

        if (isValid) {
            callAjax("POST", "/supplier/update", JSON.stringify(inputRequest), function (result) {
                if (result.status) {
                    Swal.fire({
                        icon: "success",
                        title: message,
                        showConfirmButton: false,
                        timer: 1800
                    }).then(function () {
                        window.location.href = baseURLPath + "/supplier/list";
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
        sessionStorage.removeItem("supplier_searchKey");
        filterSupplierList(1);                   // refresh list with empty search
    }

    function showFieldError(fieldSelector, message) {
        let errorDiv = $(fieldSelector).siblings(".error-messages");
        if (errorDiv.length) {
            errorDiv.text(message).removeClass("hidden");
        } else {
            Swal.fire("Error", message, "error");
        }
    }

    $(document).ready(function () {


        if ($("#tblPageList").length === 0) {
            return;
        }

        currentSortBy = $("#sortBy").val() || "";
        currentSortOrder = $("#sortOrder").val() || "";
        currentSearchKey = $("#searchInput").val().trim() || "";

        $("#SearchFields, #searchButton").off("click").on("click", handleSupplierSearch);

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            $("#clearSearchBtn").toggleClass("hidden", val === "");
        });

        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleSupplierSearch();
                e.preventDefault();
            }
        });

        $("#clearSearchBtn").off("click").on("click", onClearSearch);

        $("#ddnFilterStatus").off("change").on("change", function () {
            const selectedStatus = $("#ddnFilterStatus").val();
            sessionStorage.setItem("supplier_status", selectedStatus);
            filterSupplierList(1);
            //$(this).addClass("hidden");

        });


        if ($("#searchInput").val().trim() !== "") {
            $("#clearSearchBtn").removeClass("hidden");
        }

        const from = getQueryParam("from");

        if (from === "detail") {
            // Coming back from detail -> apply saved filters
            const savedSearch = sessionStorage.getItem("supplier_searchKey") || "";
            const savedStatus = sessionStorage.getItem("supplier_status") || "";

            $("#searchInput").val(savedSearch);
            $("#ddnFilterStatus").val(savedStatus);

            currentSearchKey = savedSearch;

            $("#clearSearchBtn").toggleClass("hidden", savedSearch === "");

            initializeSupplierDataTable();
        } else {
            initializeSupplierDataTable();
        }
    });


    window.initializeSupplierDataTable = initializeSupplierDataTable;
    window.filterSupplierList = filterSupplierList;
    window.handleSupplierSearch = handleSupplierSearch;
    window.DeleteSupplier = DeleteSupplier;
    window.SupplierSave = SupplierSave;
    window.onClearSearch = onClearSearch;

})();