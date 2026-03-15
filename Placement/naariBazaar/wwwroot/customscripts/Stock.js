(function () {
    let currentFilterBy = "";
    let currentSearchKey = "";
    let currentSortBy = "";
    let currentSortOrder = "";
    let perPageItemSize = 10;

    function initializeStockDataTable() {
        const search = $("#searchInput").val() ? $("#searchInput").val().trim() : "";
        const status = $("#ddnFilterStatus").val() || "";
        const expDate = $("#txtFilterExpireDate").val() || "";

        currentSearchKey = search;
        currentFilterBy = status;

        filterStockList(1);

        // $("#searchInput").val(currentSearchKey);

        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleStockSearch();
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

            filterStockList(1);
        });

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            sessionStorage.setItem("stock_searchKey", val);
            $("#clearSearchBtn").toggleClass("hidden", val === "");

            if (val === "") {
                filterStockList(1); // trigger refresh on clear
            }
        });

        // ❌ Clear search
        $("#clearSearchBtn").off("click").on("click", function () {
            $("#searchInput").val("");
            $(this).addClass("hidden");
            currentSearchKey = "";
            sessionStorage.removeItem("stock_searchKey");
            filterStockList(1);
        });

        // 📅 Status & Expiry filter
        $("#txtFilterExpireDate, #ddnFilterStatus").off("change").on("change", function () {
            const status = $("#ddnFilterStatus").val();
            const expDate = $("#txtFilterExpireDate").val();
            sessionStorage.setItem("stock_status", status);
            sessionStorage.setItem("stock_expiryDate", expDate);
            filterStockList(1);
        });
    }

    function handleStockSearch() {
        currentSearchKey = $("#searchInput").val().trim();
        sessionStorage.setItem("stock_searchKey", currentSearchKey);
        filterStockList(1);
    }

    function filterStockList(PageNo) {
        let pageinfo = "";
        let token = "";
        const selectedStatus = $("#ddnFilterStatus").val();
        const selectedExpiredDate = $("#txtFilterExpireDate").val();
        const filterObj = {};

        if (selectedStatus && selectedStatus !== "") filterObj.Status = selectedStatus;
        if (selectedExpiredDate) filterObj.ExpiredDate = selectedExpiredDate;

        const type = JSON.stringify(filterObj);

        pageinfo += "&token=" + token;
        pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey || "");
        pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy || "");
        pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder || "");
        pageinfo += "&pageNo=" + PageNo;
        pageinfo += "&PageSize=" + perPageItemSize;
        pageinfo += "&type=" + type;

        callAjax("GET", "/stock/filterlist?" + pageinfo, null, function (result) {
            $("#tblPageList").html(result.data || "");
            loadPagerList(result.totalCount || 0, PageNo, filterStockList);
        });
    }

    function DeleteStock(Id) {
        if (!Id) return;

        Swal.fire({
            title: "Are you sure you want to delete the selected stock?",
            showCancelButton: true,
            confirmButtonText: "Yes",
            cancelButtonText: "No"
        }).then((result) => {
            if (result.isConfirmed) {
                callAjax("POST", "/stock/delete", JSON.stringify({ Id: Id }), function (result) {
                    if (result.status) {
                        Swal.fire({
                            icon: "success",
                            title: "Deleted Successfully",
                            showConfirmButton: false,
                            timer: 1800
                        }).then(function () {
                            filterStockList(1);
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

    function StockSave(validationField, errorField, event, Id, isReadyToSale) {
        if (event && event.preventDefault) event.preventDefault();

        let txtProductId = parseInt(getSelectedTagifyItems("tagproductName", "single", "id"));
        if (isNaN(txtProductId)) {
            txtProductId = 0;
        }
        let txtSupplierId = parseInt(getSelectedTagifyItems("tagsupplier", "single", "id"));
        if (isNaN(txtSupplierId)) {
            txtSupplierId = 0;
        }
        let txtLocation = "#selectedLocation";
        const inputRequest = {
            Id: Id,
            ProductId: txtProductId,
            BatchNumber: $.trim($("#txtbatch").val()),
            UOM: $.trim($("#txtUom").val()),
            Quantity: $.trim($("#txtQuantity").val()),
            WayofSale: $.trim($("#txtwayofsale").val()),
            ItemQuantity: $.trim($("#txtitemquantity").val()),
            PurchaseRate: $.trim($("#txtpr").val()),
            RetailPrice: $.trim($("#txtRp").val()),
            MRP: $.trim($("#txtmrp").val()),
            SupplierId: txtSupplierId,
            Location: $(txtLocation).html(),
            MFD: $.trim($("#txtmfd").val()),
            ExpiredDate: $.trim($("#txtExpirydate").val()),
            Description: $.trim($("#txtdescription").val()),
            TotalQuantity: $.trim($("#txtTotalQuantity").val()),
            IsReadyToSale: isReadyToSale
        };


        const message = Id > 0 ? "Stock Updated Successfully" : "Stock Saved Successfully";

        // ✅ Call validation first
        let isValid = validateAllFields(validationField, errorField);

        if (inputRequest.ProductId === 0 || inputRequest.ProductId === undefined) {
            $("#divproductid").show();
            isValid = false;
        } else {
            $("#divproductid").hide();
        }

        if (inputRequest.SupplierId === 0 || inputRequest.SupplierId === undefined) {
            $("#divsupplierid").show();
            isValid = false;
        } else {
            $("#divsupplierid").hide();
        }

        if (inputRequest.UOM === "" || inputRequest.UOM === undefined) {
            $("#divuom").show();
            isValid = false;
        } else {
            $("#divuom").hide();
        }

        if ((inputRequest.UOM !== "Bottle" && inputRequest.UOM !== "Tablet") &&
            (

                inputRequest.WayofSale === "" || inputRequest.WayofSale === undefined)) {
            $("#divwos").show();
            isValid = false;
        } else {
            $("#divwos").hide();
        }

        if (inputRequest.Location === "" || inputRequest.Location === undefined) {
            $("#divlocation").show();
            isValid = false;
        } else {
            $("#divlocation").hide();
        }

        const mfdVal = $("#txtmfd").val();
        const expVal = $("#txtExpirydate").val();

        if (mfdVal && expVal) {

            // Split the dates
            const [mY, mM, mD] = mfdVal.split("-");
            const [eY, eM, eD] = expVal.split("-");

            const mfdDate = new Date(mY, mM - 1, mD);
            const expDate = new Date(eY, eM - 1, eD);

            const today = new Date();
            today.setHours(0, 0, 0, 0);

            if (mfdDate > today) {
                Swal.fire({
                    icon: "warning",
                    title: "Invalid Manufacturing Date!",
                    text: "Manufacturing Date cannot be in the future.",
                    showConfirmButton: false,
                    timer: 1800
                });
                return;
            }

        }

        if (parseFloat(inputRequest.ItemQuantity) === 0)
        {
            showFieldError("#txtitemquantity", "0 value is not allowed");
            isValid = false;
        }

        if (parseFloat(inputRequest.Quantity) === 0)
        {
            showFieldError("#txtQuantity", "0 value is not allowed");
            isValid = false;
        }


        if (parseFloat(inputRequest.PurchaseRate) === 0)
        {
            showFieldError("#txtpr", "0 value is not allowed");
            isValid = false;
        }

        if (parseFloat(inputRequest.RetailPrice) === 0)
        {
            showFieldError("#txtRp", "0 value is not allowed");
            isValid = false;
        }
        
        if (parseFloat(inputRequest.MRP) === 0)
        {
            showFieldError("#txtmrp", "0 value is not allowed");
            isValid = false;
        }

       
        if (isValid) {

            callAjax("POST", "/stock/update", JSON.stringify(inputRequest), function (result) {
                if (result.status) {
                    Swal.fire({
                        icon: "success",
                        title: message,
                        showConfirmButton: false,
                        timer: 1800
                    }).then(function () {
                        window.location.href = baseURLPath + "/stock/list";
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

    function getQueryParam(name) {
        const params = new URLSearchParams(window.location.search);
        return params.get(name);
    }
    function onClearSearch() {
        $("#searchInput").val("");               // clear textbox
        $("#clearSearchBtn").addClass("hidden"); // hide X
        currentSearchKey = "";                   // reset JS state
        sessionStorage.removeItem("stock_searchKey");
        filterStockList(1);                      // refresh list with empty search
    }
    $(document).ready(function () {
        if ($("#tblPageList").length === 0) {
            return;
        }

        currentSortBy = $("#sortBy").val() || "";
        currentSortOrder = $("#sortOrder").val() || "";
        currentSearchKey = $("#searchInput").val().trim() || "";

        $("#SearchFields, #searchButton").off("click").on("click", handleStockSearch);

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            $("#clearSearchBtn").toggleClass("hidden", val === "");
        });

        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleStockSearch();
                e.preventDefault();
            }
        });

        $("#clearSearchBtn").off("click").on("click", onClearSearch);

        $("#txtFilterExpireDate, #ddnFilterStatus").off("change").on("change", function () {
            const selectedStatus = $("#ddnFilterStatus").val();
            const selectedExpiredDate = $("#txtFilterExpireDate").val();
            sessionStorage.setItem("stock_status", selectedStatus);
            sessionStorage.setItem("stock_expiryDate", selectedExpiredDate);
            filterStockList(1);
            //$(this).addClass("hidden");

        });


        if ($("#searchInput").val().trim() !== "") {
            $("#clearSearchBtn").removeClass("hidden");
        }

        const from = getQueryParam("from");

        if (from === "detail") {
            // Coming back from detail -> apply saved filters
            const savedSearch = sessionStorage.getItem("stock_searchKey") || "";
            const savedStatus = sessionStorage.getItem("stock_status") || "";
            const savedDate = sessionStorage.getItem("stock_expiryDate") || "";

            $("#searchInput").val(savedSearch);
            $("#ddnFilterStatus").val(savedStatus);
            $("#txtFilterExpireDate").val(savedDate);

            currentSearchKey = savedSearch;

            $("#clearSearchBtn").toggleClass("hidden", savedSearch === "");

            initializeStockDataTable();
        } else {
            initializeStockDataTable();

        }
    });

    function showFieldError(fieldSelector, message) {
        let errorDiv = $(fieldSelector).siblings(".error-messages");
        if (errorDiv.length) {
            errorDiv.text(message).removeClass("hidden").show();
        } else {
            Swal.fire("Error", message, "error");
        }
    }
    window.initializeStockDataTable = initializeStockDataTable;
    window.filterStockList = filterStockList;
    window.handleStockSearch = handleStockSearch;
    window.DeleteStock = DeleteStock;
    window.StockSave = StockSave;
    window.onClearSearch = onClearSearch;
    window.showFieldError = showFieldError;

})();
