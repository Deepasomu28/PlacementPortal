let currentFilterBy = "";
function initializeCustomerDataTable() {
    ajaxLoad = true;


    $("#searchInput").val(currentSearchKey);

    $("#searchInput").off("keypress").keypress(function (e) {

        if (e.which == 13) {
            handleCustomerSearch();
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

        filterCustomerList(1);
    });

}
function handleCustomerSearch() {
    currentSearchKey = $("#searchInput").val().trim();
    filterCustomerList(1);
}

function filterCustomerList(PageNo) {
    let pageinfo = "";
    let token = ""; // if token needed

    pageinfo += "&token=" + token;
    pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey);
    pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy);
    pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder);
    pageinfo += "&pageNo=" + PageNo;
    pageinfo += "&PageSize=" + perPageItemSize;

    callAjax("GET", "/customer/filterlist?" + pageinfo, null, function (result) {
        $("#tblPageList").html(result.data || "");
        loadPagerList(result.totalCount || 0, PageNo, filterCustomerList);
    });
}
