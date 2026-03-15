(function () {
    let currentFilterBy = "";
    let currentSearchKey = "";
    let currentSortBy = "";
    let currentSortOrder = "";
    let perPageItemSize = 10;
function initializeDiscountDataTable() {
    const search = $("#searchInput").val() ? $("#searchInput").val().trim() : "";
    const status = $("#ddnFilterStatus").val() || "";
    const filterStartDate = $("#txtFilterStartDate").val() || "";
    const filterEndDate = $("#txtFilterEndDate").val() || "";

    currentSearchKey = search;
    currentFilterBy = status;
    filterDiscountList(1);

   // $("#searchInput").val(currentSearchKey);

    $("#searchInput").off("keypress").on("keypress", function (e) {

        if (e.which == 13) {
            handleDiscountSearch();
            e.preventDefault();
        }
    });

    $(".sortable").on("click", function () {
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

        filterDiscountList(1);
    });
    $("#searchInput").off("input").on("input", function () {
        const val = $(this).val().trim();
        currentSearchKey = val;
        sessionStorage.setItem("disc_searchKey", val);
        $("#clearSearchBtn").toggleClass("hidden", val === "");

        if (val === "") {
            filterDiscountList(1); // trigger refresh on clear
        }
    });
    // ❌ Clear search
    $("#clearSearchBtn").off("click").on("click", function () {
        $("#searchInput").val("");
        $(this).addClass("hidden");
        currentSearchKey = "";
        sessionStorage.removeItem("disc_searchKey");
        filterDiscountList(1);
    });

    // 📅 Status & date filter
    $("#txtFilterStartDate,#txtFilterEndDate, #ddnFilterStatus").off("change").on("change", function () {
        const status = $("#ddnFilterStatus").val();
        const filterStartDate = $("#txtFilterStartDate").val();
        const filterEndDate = $("#txtFilterEndDate").val();
        sessionStorage.setItem("disc_status", status);
        sessionStorage.setItem("disc_startDate", filterStartDate);
        sessionStorage.setItem("disc_endDate", filterEndDate);
        filterDiscountList(1);
    });
}
function handleDiscountSearch() {
    currentSearchKey = $("#searchInput").val().trim();
    sessionStorage.setItem("disc_searchKey", currentSearchKey);
    filterDiscountList(1);
}

function filterDiscountList(PageNo) {
    let pageinfo = "";
    let token = ""; // if token needed
    const selectedStatus = $("#ddnFilterStatus").val();
    const startDate = $("#txtFilterStartDate").val();
    const endDate = $("#txtFilterEndDate").val();
    let isActive = null;
    if (selectedStatus === "Active") {
        isActive = true;
    } else if (selectedStatus) {
        isActive = false;
    }

    let filterObj = {};
    if (isActive !== null) filterObj.IsActive = isActive;
    if (startDate) filterObj.StartDate = startDate;
    if (endDate) filterObj.EndDate = endDate;

    let type = JSON.stringify(filterObj);
    pageinfo += "&token=" + token;
    pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey || "");
    pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy || "");
    pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder || "");
    pageinfo += "&pageNo=" + PageNo;
    pageinfo += "&PageSize=" + perPageItemSize;
    pageinfo = pageinfo + "&type=" + type;

    callAjax("GET", "/discount/filterlist?" + pageinfo, null, function (result) {
        $("#tblPageList").html(result.data || "");
        loadPagerList(result.totalCount || 0, PageNo, filterDiscountList);
    });
}

function DeleteDiscount(Id) {
    if (!Id) return;

    Swal.fire({
        title: "Are you sure you want to delete the selected discount?",
        showCancelButton: true,
        confirmButtonText: "Yes",
        cancelButtonText: "No"
    }).then((result) => {
        if (result.isConfirmed) {
            callAjax("POST", "/discount/delete", JSON.stringify({ Id: Id }), function (result) {
                if (result.status) {
                    Swal.fire({
                        icon: "success",
                        title: "Deleted Successfully",
                        showConfirmButton: false,
                        timer: 1800
                    }).then(function () {
                        filterDiscountList(1);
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

function DiscountSave(validationField, errorField, event, Id) {
    if (event && event.preventDefault) event.preventDefault();
    let batchList = [];
    let discountFor = $("input[name='discountFor']:checked").val();
    let statusVal = $("#ddnStatus").val();
    let dosageForm = "";
    let isValid = true;
    const typeVal = $("#ddnSelectType").val();
    const categoryVal = $("#ddnCategory").val();
    let pharmacyVal = [];

    if (discountFor === 'Specific') {
        dosageForm = $("#ddnDosageForm").val();
        if (tagBatchInstance && tagBatchInstance.value) {
            batchList = tagBatchInstance.value.map(item => ({
                productId: item.id,
                productName: item.value
            }));
        }
    }

    if (tagPharmacyInstance && tagPharmacyInstance.value) {
        pharmacyVal = tagPharmacyInstance.value.map(item => ({
            pharmacyId: item.id,
            pharmacyName: item.value
        }));
    }

    const $startDate = $("#txtStartDate");
    const $endDate = $("#txtEndDate");

    if ($startDate.length && $startDate.val() && $endDate.length && $endDate.val()) {
        const [startY, startM, startD] = $startDate.val().split('-');
        const [endY, endM, endD] = $endDate.val().split('-');

        const startDate = new Date(startY, startM - 1, startD);
        const endDate = new Date(endY, endM - 1, endD);

        const today = new Date();
        today.setHours(0, 0, 0, 0);

        if (startDate > endDate) {
            Swal.fire({
                icon: 'error',
                title: 'Invalid Date',
                text: 'Start Date cannot be after End Date!',
                showConfirmButton: false,
                timer: 1800
            });
            return;
        }
    }


    if (!validateAllFields(validationField, errorField)) {
        isValid = false;
    }

    if (!statusVal) {
        $("#divstatus").show();
        isValid = false;
    } else {
        $("#divstatus").hide();
    }
    if (!typeVal) {
        $("#divtype").show();
        isValid = false;
    } else {
        $("#divtype").hide();
    }
    if (typeVal == "Category")
    {
        if (!categoryVal)
        {
            Swal.fire({
                icon: 'warning',
                title: 'Please select a category!',
                showConfirmButton: true,
                confirmButtonText: 'OK'
            });
            isValid = false;
        }
    } else if (typeVal == "Pharmacy")
    {
        if (pharmacyVal.length == 0)
        {
            Swal.fire({
                icon: 'warning',
                title: 'Please select at least one pharmacy!',
                showConfirmButton: true,
                confirmButtonText: 'OK'
            });
            isValid = false;
        }
    }
    else if (typeVal == "Product")
    {
        if (discountFor == "Specific" && batchList.length == 0) {
            Swal.fire({
                icon: 'warning',
                title: 'Please select at least one product!',
                showConfirmButton: true,
                confirmButtonText: 'OK'
            });
            isValid = false;
        }
    }

    if (!isValid) return;

    const inputRequest = {
        Id: Id,
        DiscountName: $.trim($("#txtDiscountName").val()),
        DiscountCode: $.trim($("#txtDiscountCode").val()),
        DiscountType: $("input[name='discountType']:checked").val(),
        StartDate: $.trim($("#txtStartDate").val()),
        EndDate: $.trim($("#txtEndDate").val()),
        DiscountAmount: $.trim($("#txtDiscountAmount").val()),
        DiscountFor: typeVal === "Product" ? discountFor : null,
        IsActive: statusVal === "Active",
        DosageForm: dosageForm,
        Products: batchList,
        Type: typeVal,
        Category: categoryVal,
        Pharmacy: pharmacyVal
    };

    const message = Id > 0 ? "Discount Updated Successfully" : "New Discount Saved Successfully";

    callAjax("POST", "/discount/update", JSON.stringify(inputRequest), function (result) {
        if (result.status) {
            Swal.fire({
                icon: "success",
                title: message,
                showConfirmButton: false,
                timer: 1800
            }).then(function () {
                window.location.href = baseURLPath + "/discount/list";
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

    function getQueryParam(name) {
        const params = new URLSearchParams(window.location.search);
        return params.get(name);
    }
    function onClearSearch() {
        $("#searchInput").val("");               // clear textbox
        $("#clearSearchBtn").addClass("hidden"); // hide X
        currentSearchKey = "";                   // reset JS state
        sessionStorage.removeItem("disc_searchKey");
        filterDiscountList(1);                      // refresh list with empty search

    }
    $(document).ready(function () {
        if ($("#tblPageList").length === 0) {
            return;
        }

        currentSortBy = $("#sortBy").val() || "";
        currentSortOrder = $("#sortOrder").val() || "";
        currentSearchKey = $("#searchInput").val().trim() || "";

        $("#SearchFields, #searchButton").off("click").on("click", handleDiscountSearch);

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            $("#clearSearchBtn").toggleClass("hidden", val === "");
        });

        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleDiscountSearch();
                e.preventDefault();
            }
        });

        $("#clearSearchBtn").off("click").on("click", onClearSearch);

        $("#txtFilterStartDate,#txtFilterEndDate, #ddnFilterStatus").off("change").on("change", function () {
            const status = $("#ddnFilterStatus").val();
            const filterStartDate = $("#txtFilterStartDate").val();
            const filterEndDate = $("#txtFilterEndDate").val();
            sessionStorage.setItem("disc_status", status);
            sessionStorage.setItem("disc_startDate", filterStartDate);
            sessionStorage.setItem("disc_endDate", filterEndDate);
            filterDiscountList(1);
        });


        if ($("#searchInput").val().trim() !== "") {
            $("#clearSearchBtn").removeClass("hidden");
        }

        const from = getQueryParam("from");

        if (from === "detail") {
            // Coming back from detail -> apply saved filters
            const savedSearch = sessionStorage.getItem("disc_searchKey") || "";
            const savedStatus = sessionStorage.getItem("disc_status") || "";
            const startDate = sessionStorage.getItem("disc_startDate") || "";
            const endDate = sessionStorage.getItem("disc_endDate") || "";

            $("#searchInput").val(savedSearch);
            $("#ddnFilterStatus").val(savedStatus);
            $("#txtFilterStartDate").val(startDate);
            $("#txtFilterEndDate").val(endDate);

            currentSearchKey = savedSearch;

            $("#clearSearchBtn").toggleClass("hidden", savedSearch === "");

            initializeDiscountDataTable();
        } else {
            initializeDiscountDataTable();
        }
    });

    window.initializeDiscountDataTable = initializeDiscountDataTable;
    window.filterDiscountList = filterDiscountList;
    window.handleDiscountSearch = handleDiscountSearch;
    window.DeleteDiscount = DeleteDiscount;
    window.DiscountSave = DiscountSave;
    window.onClearSearch = onClearSearch;

})();
