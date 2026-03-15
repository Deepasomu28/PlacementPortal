(function () {
    let currentFilterBy = "";
    let currentSearchKey = "";
    let currentSortBy = "";
    let currentSortOrder = "";
    let perPageItemSize = 10;
    window.orderItems = window.orderItems || [];

    function initializeOrdersDataTable() {
        ajaxLoad = true;
        const search = $("#searchInput").val() ? $("#searchInput").val().trim() : "";
        const status = $("#ddnFilterStatus").val() || "";
        const orderDate = $("#txtFilterOrderDate").val() || "";

        currentSearchKey = search;
        currentFilterBy = status;

        filterOrdersList(1);

        // $("#searchInput").val(currentSearchKey);


        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleordersSearch();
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

            filterOrdersList(1);
        });


        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            sessionStorage.setItem("orders_searchKey", val);
            $("#clearSearchBtn").toggleClass("hidden", val === "");

            if (val === "") {
                filterOrdersList(1); // trigger refresh on clear
            }
        });

        // ❌ Clear search
        $("#clearSearchBtn").off("click").on("click", function () {
            $("#searchInput").val("");
            $(this).addClass("hidden");
            currentSearchKey = "";
            sessionStorage.removeItem("orders_searchKey");
            filterOrdersList(1);
        });

        // 📅 Status & OrderDate filter
        $("#txtFilterOrderDate, #ddnFilterStatus").off("change").on("change", function () {
            const status = $("#ddnFilterStatus").val();
            const orderDate = $("#txtFilterOrderDate").val();
            sessionStorage.setItem("orders_status", status);
            sessionStorage.setItem("orders_orderDate", orderDate);
            filterOrdersList(1);
        });
    }


    function handleordersSearch() {
        currentSearchKey = $("#searchInput").val().trim();
        sessionStorage.setItem("orders_searchKey", currentSearchKey);
        filterOrdersList(1);
    }

    function filterOrdersList(PageNo) {
        let pageinfo = "";
        let token = ""; // if token needed

        const selectedStatus = $("#ddnFilterStatus").val();
        const selectedOrderDate = $("#txtFilterOrderDate").val();

        let filterObj = {};
        if (selectedStatus && selectedStatus !== "") filterObj.Status = selectedStatus;
        if (selectedOrderDate) filterObj.OrderDate = selectedOrderDate;

        const type = JSON.stringify(filterObj);

        pageinfo += "&token=" + token;
        pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey || "");
        pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy || "");
        pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder || "");
        pageinfo += "&pageNo=" + PageNo;
        pageinfo += "&PageSize=" + perPageItemSize;
        pageinfo += "&type=" + type;

        callAjax("GET", "/orders/filterlist?" + pageinfo, null, function (result) {
            $("#tblPageList").html(result.data || "");
            loadPagerList(result.totalCount || 0, PageNo, filterOrdersList);
        });
    }

    function DeleteOrders(Id) {
        if (!Id) return;

        Swal.fire({
            title: "Are you sure you want to delete the selected order?",
            showCancelButton: true,
            confirmButtonText: "Yes",
            cancelButtonText: "No"
        }).then((result) => {
            if (result.isConfirmed) {
                callAjax("POST", "/orders/delete", JSON.stringify({ Id: Id }), function (res) {
                    if (res.status) {
                        Swal.fire({
                            icon: "success",
                            title: "Deleted Successfully",
                            showConfirmButton: false,
                            timer: 1800
                        }).then(function () {
                            filterOrdersList(1);
                        });
                    } else {
                        Swal.fire("Error", res.message || "Delete failed", "error");
                    }
                }, true);
            } else {
                Swal.fire("Cancelled", "Your data is safe :)", "info");
            }
        });
    }

    // ✅ Function to rebuild orderItems from DOM
    function rebuildOrderItems() {
        orderItems = [];
        let isValid = true;

        $("#orderItemsContainer .item-details").each(function () {
            let $row = $(this);

            // Extract suffix from unique ID
            let suffix = $row.find("textarea[id^='tagproductName']").attr("id").split("_")[1];

            let tagifyInstance = $row.find("textarea[id^='tagproductName']")[0].tagify;
            let product = tagifyInstance && tagifyInstance.value.length > 0 ? tagifyInstance.value[0] : null;

            let quantity = parseFloat($("#txtitemquantity_" + suffix).val()) || 0;
            let price = parseFloat($("#txtprice_" + suffix).val()) || 0;
            let discount = parseFloat($("#txtdiscount_" + suffix).val()) || 0;
            let gst = parseFloat($("#txtgst_" + suffix).val()) || 0;

            const baseAmount = quantity * price;
            const discountAmount = (baseAmount * discount) / 100;
            const gstAmount = ((baseAmount - discountAmount) * gst) / 100;
            const grandTotal = baseAmount - discountAmount + gstAmount;

            let item = {
                ProductId: product ? parseInt(product.id) : 0,
                ProductName: product ? product.value : "",   
                Unit: $("#ddluom_" + suffix).val(),
                Quantity: quantity,
                Price: price,
                Discount: discount,
                GST: gst,   
                GrandTotal: grandTotal
            };

            // Validation
            if (item.ProductId === 0) {
                $("#divproductid_" + suffix).show();
                isValid = false;
            } else {
                $("#divproductid_" + suffix).hide();
            }

            if (!item.Unit) {
                $("#divuom_" + suffix).show();
                isValid = false;
            } else {
                $("#divuom_" + suffix).hide();
            }

            orderItems.push(item);
        });

        console.log("Rebuilt Items:", orderItems);
        return isValid;
    }

    function mapConfirmToDeliveryStatus(isConfirm) {
        switch (isConfirm) {
            case 0: return "Pending";
            case 1: return "Delivered";
            case 2: return "Cancelled";
            default: return "";
        }
    }
    /**
     * OrdersSave
     * isConfirm:
     *  0 = Save as Draft
     *  1 = Confirm Order
     *  2 = Cancel Order
     */
    function OrdersSave(validationField, errorField, event, Id, isConfirm) {
        if (event && event.preventDefault) event.preventDefault();

        //let isValidItems = rebuildOrderItems();
        //if (!isValidItems) return;

        var emptyFileJson = { UniqueFileName: "" };
        let totalAmt = $.trim($("#txtTotalamount").val()) || 0.00;
        console.log("Rebuilt Items:", orderItems);
        const inputRequest = {
            Id: Id,
            CustomerName: $.trim($("#txtCustomerName").val()),
            OrderDate: $.trim($("#txtOrderDate").val()),
            PrescriptionStatus: $.trim($("#txtpresstatus").val()),
            PhoneNumber: $.trim($("#txtPhoneNumber").val()),
            AddressLine1: $.trim($("#txtAddressLine1").val()),
            AddressLine2: $.trim($("#txtAddressLine2").val()),
            City: $.trim($("#txtCity").val()),
            State: $.trim($("#ddlstate").val()),
            Country: $.trim($("#ddlcountry").val()),
            ZipCode: $.trim($("#txtZipCode").val()),
            TotalAmount: totalAmt ,
            PaymentMethod: $.trim($("#ddlpaymentType").val()),
            PaymentStatus: $.trim($("#ddlpaymentStatus").val()),
            DeliveryType: $.trim($("#ddldeliveryType").val()),
            DeliveryStatus: $.trim($("#ddldeliveryStatus").val()),
            PrescriptionData: emptyFileJson,
            Items: orderItems,
            IsConfirm: isConfirm ?? 0
        };

        

        // ✅ Validation (full for confirm/cancel, lighter for draft)
        let isValid = true;
        //const message = Id > 0 ? "Order Updated Successfully" : "Order Saved Successfully";

        isValid = validateAllFields(validationField, errorField);
        if (inputRequest.DeliveryStatus === "Delivered" && (!inputRequest.Items || inputRequest.Items.length === 0)) {
            Swal.fire({
                icon: "error",
                title: "Order cannot be marked as Delivered without items.",
                showConfirmButton: true,
           
            });
            isValid = false;
        }
       


        inputRequest.DeliveryStatus = mapConfirmToDeliveryStatus(inputRequest.IsConfirm);
        $("#ddldeliveryStatus").val(inputRequest.DeliveryStatus);

        // ✅ Message based on isConfirm
        let message = "Order Saved Successfully";
        if (isConfirm === 0) {
            message = "Draft Saved Successfully";
        } else if (isConfirm === 1) {
            message = "Order Confirmed Successfully";
        } else if (isConfirm === 2) {
            message = "Order Cancelled Successfully";
        }

        // Only add these if DeliveryType is HomeDelivery
        if ($.trim($("#ddldeliveryType").val()) === "HomeDelivery") {
            inputRequest.DeliveryDate = $.trim($("#deliveryDate").val());
            inputRequest.DeliveryPerson = $.trim($("#txtdelivaryperson").val());
            inputRequest.DeliveryProofData = emptyFileJson;
        }
        if (inputRequest.State === "" || inputRequest.State === undefined) {
            $("#divstate").show();
            isValid = false;
        }
        else {
            $("#divstate").hide();
        }
        if (inputRequest.Country === "" || inputRequest.Country === undefined) {
            $("#divcountry").show();
            isValid = false;
        }
        else {
            $("#divcountry").hide();
        }
        if (inputRequest.PaymentMethod === "" || inputRequest.PaymentMethod === undefined) {
            $("#divpaymenttype").show();
            isValid = false;
        }
        else {
            $("#divpaymenttype").hide();
        }
        if (inputRequest.PaymentStatus === "" || inputRequest.PaymentStatus === undefined) {
            $("#divpaymentStatus").show();
            isValid = false;
        }
        else {
            $("#divpaymentStatus").hide();
        }
        //if (inputRequest.DeliveryType === "" || inputRequest.DeliveryType === undefined) {
        //    $("#divdeliverytype").show();
        //    isValid = false;
        //}
        //else {
        //    $("#divdeliverytype").hide();
        //}
        if (inputRequest.DeliveryStatus === "" || inputRequest.DeliveryStatus === undefined) {
            $("#divdeliveryStatus").show();
            isValid = false;
        }
        else {
            $("#divdeliveryStatus").hide();
        }

        const customerName = $("#txtCustomerName").val().trim();
        const customerErrorDiv = $("#txtCustomerName").nextAll(".error-messages").first();

        if (customerName == "")
        {
            customerErrorDiv.text("Please enter Customer Name").show();
            isValid = false;
        } else if (!/^[a-zA-Z\s]+$/.test(customerName))
        {
            customerErrorDiv.text("CustomerName should contain only letters").show();
            isValid = false;
        } else {
            customerErrorDiv.hide();
        }

        const city = $("#txtCity").val().trim();
        const cityErrorDiv = $("#txtCity").nextAll(".error-messages").first();

        if (city == "")
        {
            cityErrorDiv.text("Please enter City").show();
            isValid = false;
        } else if (!/^[a-zA-Z\s]+$/.test(city))
        {
            cityErrorDiv.text("City should contain only letters").show();
            isValid = false;
        } else {
            cityErrorDiv.hide();
        }

        const phoneRegex = /^\d{10}$/;

        let PhoneNumber = inputRequest.PhoneNumber.replace(/\D/g, '');
        if (!PhoneNumber) {
            $("#txtPhoneNumber").siblings(".error-messages").show().text("Please enter phone number.");
            isValid = false;
        } else if (!phoneRegex.test(PhoneNumber)) {
            $("#txtPhoneNumber").siblings(".error-messages").show().text("phone number must be exactly 10 digits.");
            isValid = false;
        } else {
            $("#txtPhoneNumber").siblings(".error-messages").hide();
        }

       
        if (isValid) {

            callAjax("POST", "/orders/update", JSON.stringify(inputRequest), function (res) {
                if (res.status) {
                    Swal.fire({
                        icon: "success",
                        title: message,
                        showConfirmButton: false,
                        timer: 1800
                    }).then(function () {
                        window.location.href = baseURLPath + "/orders/list";
                    });
                } else {
                    Swal.fire({
                        icon: "error",
                        title: res.message || "Something went wrong",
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
        sessionStorage.removeItem("orders_searchKey");
        filterOrdersList(1);                      // refresh list with empty search
    }
    $(document).ready(function () {
        if ($("#tblPageList").length === 0) {
            return;
        }

        currentSortBy = $("#sortBy").val() || "";
        currentSortOrder = $("#sortOrder").val() || "";
        currentSearchKey = $("#searchInput").val().trim() || "";

        $("#SearchFields, #searchButton").off("click").on("click", handleordersSearch);
        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            $("#clearSearchBtn").toggleClass("hidden", val === "");
        });

        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleordersSearch();
                e.preventDefault();
            }
        });

        $("#clearSearchBtn").off("click").on("click", onClearSearch);

        $("#txtFilterOrderDate, #ddnFilterStatus").off("change").on("change", function () {
            const selectedStatus = $("#ddnFilterStatus").val();
            const selectedOrderDate = $("#txtFilterOrderDate").val();
            sessionStorage.setItem("orders_status", selectedStatus);
            sessionStorage.setItem("orders_orderDate", selectedOrderDate);
            filterOrdersList(1);
            //$(this).addClass("hidden");

        });

        if ($("#searchInput").val().trim() !== "") {
            $("#clearSearchBtn").removeClass("hidden");
        }

        const from = getQueryParam("from");

        if (from === "detail") {
            // Coming back from detail -> apply saved filters
            const savedSearch = sessionStorage.getItem("orders_searchKey") || "";
            const savedStatus = sessionStorage.getItem("orders_status") || "";
            const savedDate = sessionStorage.getItem("orders_orderDate") || "";

            $("#searchInput").val(savedSearch);
            $("#ddnFilterStatus").val(savedStatus);
            $("#txtFilterOrderDate").val(savedDate);

            currentSearchKey = savedSearch;

            $("#clearSearchBtn").toggleClass("hidden", savedSearch === "");

            initializeOrdersDataTable();
        } else {
            initializeOrdersDataTable();
        }
    });

    function downloadOrderReceipt(id) {
        if (!id || id <= 0) {
            alert("Invalid order.");
            return;
        }
        const url = baseURLPath + "/orders/receipt?id=" + id;
        window.location.href = url; // triggers file download
    }


    window.initializeOrdersDataTable = initializeOrdersDataTable;
    window.filterOrdersList = filterOrdersList;
    window.handleordersSearch = handleordersSearch;
    window.DeleteOrders = DeleteOrders;
    window.OrdersSave = OrdersSave;
    window.onClearSearch = onClearSearch;
    window.rebuildOrderItems = rebuildOrderItems;
    window.downloadOrderReceipt = downloadOrderReceipt;

})();

