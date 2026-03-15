let currentFilterBy = "";
function initializeNotificationDataTable() {
    ajaxLoad = true;


    $("#searchInput").val(currentSearchKey);

    $("#searchInput").off("keypress").keypress(function (e) {

        if (e.which == 13) {
            handleNotificationSearch();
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

        filterNotificationList(1);
    });

}
function handleNotificationSearch() {
    currentSearchKey = $("#searchInput").val().trim();
    filterNotificationList(1);
}

function filterNotificationList(PageNo) {
    let pageinfo = "";
    let token = ""; 

    pageinfo += "&token=" + token;
    pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey);
    pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy);
    pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder);
    pageinfo += "&pageNo=" + PageNo;
    pageinfo += "&PageSize=" + perPageItemSize;

    callAjax("GET", "/notification/filterlist?" + pageinfo, null, function (result) {
        $("#tblPageList").html(result.data || "");
        loadPagerList(result.totalCount || 0, PageNo, filterNotificationList);
    });
}

function notificationsave(validationField, errorField, event, Id) {
    if (event && event.preventDefault) event.preventDefault();

    const inputRequest = {
        Id: Id,
        UserId: $.trim($("#txtUserId").val()),
        Title: $.trim($("#txtTitle").val()),
        Message: $.trim($("#txtMessage").val()),
        NotificationType: $.trim($("#txtNotificationType").val()),
        ReferenceId: $.trim($("#txtReferenceId").val()),
        EntityType: $.trim($("#txtEntityType").val()),
        IsRead: $.trim($("#txtIsRead").val())
    };

    //const message = Id > 0 ? "Record Updated Successfully" : "New Record Saved Successfully";
    const message = "New Record Saved Successfully";


    isValid = validateAllFields(validationField, errorField);

    if (isValid) {
        callAjax("POST", "/notification/update", JSON.stringify(inputRequest), function (result) {
            if (result.status) {
                Swal.fire({
                    icon: "success",
                    title: message,
                    showConfirmButton: false,
                    timer: 1800
                }).then(function () {
                    window.location.href = baseURLPath + "/notification/list";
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

$(document).ready(function () {
    currentSortBy = $('#sortBy').val() || '';
    currentSortOrder = $('#sortOrder').val() || '';
    currentSearchKey = $('#searchInput').val().trim() || '';

    $("#SearchFields, #searchButton").on("click", handleNotificationSearch);

    $("#searchInput").on("input", function () {
        const val = $(this).val().trim();
        currentSearchKey = val;
        $("#clearSearchBtn").toggleClass("hidden", val === "");
    });

    $("#searchInput").on("keypress", function (e) {
        if (e.which === 13) handleNotificationSearch();
    });

    $("#clearSearchBtn").on("click", function () {
        $("#searchInput").val("");
        currentSearchKey = "";
        filterNotificationList(1);
        $(this).addClass("hidden");
    });

    if ($("#searchInput").val().trim() !== "") {
        $("#clearSearchBtn").removeClass("hidden");
    }
});
