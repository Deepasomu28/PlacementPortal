(function () {
    let currentFilterBy = "";
    let currentSearchKey = "";
    let currentSortBy = "";
    let currentSortOrder = "";
    let perPageItemSize = 10;

    function initializeRoleDataTable() {
        /* ajaxLoad = true;*/
        const search = $("#searchInput").val() ? $("#searchInput").val().trim() : "";
        currentSearchKey = search;

        filterListData(1);

        //  $("#searchInput").val(currentSearchKey);


        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleSearch();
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

            filterListData(1);
        });
        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            sessionStorage.setItem("role_searchKey", val);
            $("#clearSearchBtn").toggleClass("hidden", val === "");

            if (val === "") {
                filterListData(1); // trigger refresh on clear
            }
        });
        // ❌ Clear search
        $("#clearSearchBtn").off("click").on("click", function () {
            $("#searchInput").val("");
            $(this).addClass("hidden");
            currentSearchKey = "";
            sessionStorage.removeItem("role_searchKey");
            window.location.href = baseURLPath + '/Role/List';
        });
    }
    function handleSearch() {
        currentSearchKey = $("#searchInput").val().trim();
        sessionStorage.setItem("role_searchKey", currentSearchKey);
        filterListData(1);
    }
    function filterListData(PageNo) {
        let pageinfo = "";
        let token = "";
        pageinfo = pageinfo + "&token=" + token;
        pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey || "");
        pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy || "");
        pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder || "");
        pageinfo = pageinfo + "&pageNo=" + PageNo;
        pageinfo = pageinfo + "&PageSize=" + perPageItemSize;

        callAjax("GET", "/role/filterlist?" + pageinfo, null, function (result) {
            $("#tblPageList").html(result.data || "");

            loadPagerList(result.totalCount || 0, PageNo, filterListData);
        });
    }



    function Deleterole(Id) {
        let inputRequest = {
            Id: Id
        };

        Swal.fire({
            title: "Are you sure want to delete selected item?",
            confirmButtonText: 'Yes',
            denyButtonText: 'No',
            showCancelButton: true,
            showConfirmButton: true
        }).then((result) => {
            if (result.isConfirmed) {
                callAjax("POST", "/role/delete", JSON.stringify(inputRequest), function (result) {
                    if (result.status) {
                        Swal.fire({
                            icon: "success",
                            title: "Deleted Successfully",
                            showConfirmButton: false,
                            timer: 1800
                        }).then(function () {
                            filterListData(1);
                        });
                    } else {
                        Swal.fire("Error", result.message || "Delete failed", "error");
                    }
                }, true);
            }
            else {
                Swal.fire("Cancelled", "Your data is safe :)", "error");
            }
        });
    }

    function rolesave(validationField, errorField, event, Id) {
        if (event && event.preventDefault) event.preventDefault();

        let isValid = true;

        // Collect inputs
        let txtname = $("#txtname").val().trim();
        let txtdescription = $("#txtdescription").val().trim();
        let status = $("#ddlstatus").val();
        let moduleList = tagify.value.map(x => x.id || x.value).join(",");

        if (!moduleList) {
            Swal.fire({
                icon: "error",
                title: "Modules field cannot be empty.",
                showConfirmButton: false,
                timer: 1800
            });
            isValid = false;
        }
        if (!txtname) {
            $("#divRoleName").show();
            isValid = false;
        }else {
            $("#divRoleName").hide();
        }
        if (!status) {
            $("#divstatus").show();
            isValid = false;
        }else {
            $("#divstatus").hide();
        }
        isValid = isValid && validateAllFields(validationField, errorField);
        if (!isValid) return;

        let selectedModules = moduleList.split(",").map(x => x.trim());
        let tableModules = [];

        $("#permissionTableBody tr").each(function ()
        {
            tableModules.push($(this).data("module-name"));
        });

        let missingModules = selectedModules.filter(m => !tableModules.includes(m));

        if (missingModules.length > 0)
        {
            Swal.fire
            ({
                icon: "error",
                title: `Please add permissions for: ${missingModules.join(", ")}`,
                showConfirmButton: false,
                timer: 1800
            });
            return; 
        }

        let permissions = [];
        $("#permissionTableBody tr").each(function () {
            let moduleName = $(this).data("module-name");
            permissions.push({
                Module: moduleName,
                Add: $(this).find("td:eq(1) input").is(":checked"),
                Edit: $(this).find("td:eq(2) input").is(":checked"),
                Delete: $(this).find("td:eq(3) input").is(":checked"),
                View: $(this).find("td:eq(4) input").is(":checked"),
                Approval: $(this).find("td:eq(5) input").is(":checked")
            });
        });

        const inputRequest = {
            Id: Id,
            Name: txtname,
            Description: txtdescription,
            Status: status,
            ModuleId: moduleList,
            Permissions: permissions
        };
        const message = Id > 0 ? "Role Updated Successfully" : "Role Saved Successfully";

        callAjax("POST", "/role/update", JSON.stringify(inputRequest), function (res) {
            if (res.status) {
                Swal.fire({
                    icon: "success",
                    title: message,
                    showConfirmButton: false,
                    timer: 1800
                    }).then(function () {
                        window.location.href = baseURLPath + "/role/list";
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

    function getQueryParam(name) {
        const params = new URLSearchParams(window.location.search);
        return params.get(name);
    }
    function onClearSearch() {
        $("#searchInput").val("");               // clear textbox
        $("#clearSearchBtn").addClass("hidden"); // hide X
        currentSearchKey = "";                   // reset JS state
        sessionStorage.removeItem("role_searchKey");
        filterListData(1);                      // refresh list with empty search
    }
    $(document).ready(function () {
        if ($("#tblPageList").length === 0) {
            return;
        }
        currentSortBy = $("#sortBy").val() || "";
        currentSortOrder = $("#sortOrder").val() || "";
        currentSearchKey = $("#searchInput").val().trim() || "";

        $("#SearchFields, #searchButton").off("click").on("click", handleSearch);

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            $("#clearSearchBtn").toggleClass("hidden", val === "");
        });
        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleSearch(); e.preventDefault();
            }
        });

        $("#clearSearchBtn").off("click").on("click", function () {
            $("#searchInput").val("");
            $(this).addClass("hidden");
            currentSearchKey = "";
            sessionStorage.removeItem("role_searchKey");
            filterListData(1);

        });

        if ($("#searchInput").val().trim() !== "") {
            $("#clearSearchBtn").removeClass("hidden");
        }
        const from = getQueryParam("from");

        if (from === "detail") {
            // Coming back from detail -> apply saved filters
            const savedSearch = sessionStorage.getItem("role_searchKey") || "";

            $("#searchInput").val(savedSearch);
            currentSearchKey = savedSearch;

            $("#clearSearchBtn").toggleClass("hidden", savedSearch === "");

            initializeRoleDataTable();
        } else {
            initializeRoleDataTable();
        }
    });
    window.initializeRoleDataTable = initializeRoleDataTable;
    window.filterListData = filterListData;
    window.handleSearch = handleSearch;
    window.Deleterole = Deleterole;
    window.rolesave = rolesave;
    window.onClearSearch = onClearSearch;

})();