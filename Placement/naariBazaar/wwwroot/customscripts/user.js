(function () {
    var profilePicData = { UniqueFileName: "" };
    let currentFilterBy = "";
    let currentSearchKey = "";
    let currentSortBy = "";
    let currentSortOrder = "";
    let perPageItemSize = 10;

    function initializeUserDataTable() {
        ajaxLoad = true;

        const search = $("#searchInput").val() ? $("#searchInput").val().trim() : "";
        const status = $("#ddnFilterStatus").val() || "";
        const expDate = $("#txtFilterExpireDate").val() || "";

        currentSearchKey = search;
        currentFilterBy = status;

        filterUserList(1);

        // $("#searchInput").val(currentSearchKey);

        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleUserSearch();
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

            filterUserList(1);
        });

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            sessionStorage.setItem("user_searchKey", val);
            $("#clearSearchBtn").toggleClass("hidden", val === "");

            if (val === "") {
                filterUserList(1); // trigger refresh on clear
            }
        });

        // ❌ Clear search
        $("#clearSearchBtn").off("click").on("click", function () {
            $("#searchInput").val("");
            $(this).addClass("hidden");
            currentSearchKey = "";
            sessionStorage.removeItem("user_searchKey");
            filterUserList(1);
        });

        // Status & Role filters
        $("#ddnFilterRole, #ddnFilterStatus").off("change").on("change", function () {
            const status = $("#ddnFilterStatus").val();
            const role = $("#ddnFilterRole").val();
            sessionStorage.setItem("user_status", status);
            sessionStorage.setItem("user_role", role);
            filterUserList(1);
        });
    }

    function handleUserSearch() {
        currentSearchKey = $("#searchInput").val().trim();
        sessionStorage.setItem("user_searchKey", currentSearchKey);
        filterUserList(1);
    }

    function filterUserList(PageNo) {
        let pageinfo = "";
        let token = ""; // if token needed
        const selectedStatus = $("#ddnFilterStatus").val();
        const selectedRole = $("#ddnFilterRole").val();
        let isActive = null;
        if (selectedStatus === "Active") {
            isActive = true;
        } else if (selectedStatus) {
            isActive = false;
        }

        let filterObj = {};
        if (isActive !== null) filterObj.IsActive = isActive;
        if (selectedRole && selectedRole !== "0") filterObj.RoleId = selectedRole;

        const type = JSON.stringify(filterObj);

        pageinfo += "&token=" + token;
        pageinfo += "&SearchKey=" + encodeURIComponent(currentSearchKey || "");
        pageinfo += "&SortBy=" + encodeURIComponent(currentSortBy || "");
        pageinfo += "&SortOrder=" + encodeURIComponent(currentSortOrder || "");
        pageinfo += "&pageNo=" + PageNo;
        pageinfo += "&PageSize=" + perPageItemSize;
        pageinfo += "&type=" + type;

        callAjax("GET", "/user/filterlist?" + pageinfo, null, function (result) {
            $("#tblPageList").html(result.data || "");
            loadPagerList(result.totalCount || 0, PageNo, filterUserList);
        });
    }

    function DeleteUser(Id) {
        if (!Id) return;

        Swal.fire({
            title: "Are you sure you want to delete the selected user?",
            showCancelButton: true,
            confirmButtonText: "Yes",
            cancelButtonText: "No"
        }).then((result) => {
            if (result.isConfirmed) {
                callAjax("POST", "/user/delete", JSON.stringify({ Id: Id }), function (result) {
                    if (result.status) {
                        Swal.fire({
                            icon: "success",
                            title: "Deleted Successfully",
                            showConfirmButton: false,
                            timer: 1800
                        }).then(function () {
                            filterUserList(1);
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

    function UserSave(validationField, errorField, event, Id) {
        if (event && event.preventDefault) event.preventDefault();
        let txtRoleId = parseInt(getSelectedTagifyItems("tagroleName", "single", "id"));
        if (isNaN(txtRoleId)) {
            txtRoleId = 0;
        }
        let statusVal = $("#ddnStatus").val();
        if (statusVal === "" || statusVal === undefined) {
            $("#divstatus").show();
            isValid = false;
        } else {
            $("#divstatus").hide();
        }

        const inputRequest = {
            Id: Id,
            Name: $.trim($("#txtName").val()),
            Email: $.trim($("#txtEmail").val()),
            Phone: $.trim($("#txtPhoneNumber").val()),
            RoleId: txtRoleId,
            AddressLine1: $.trim($("#txtAddressLine1").val()),
            AddressLine2: $.trim($("#txtAddressLine2").val()),
            City: $.trim($("#txtCity").val()),
            State: $.trim($("#ddnState").val()),
            Country: $.trim($("#ddnCountry").val()),
            ZipCode: $.trim($("#txtZipCode").val()),
            ProfilePicData: profilePicData || { UniqueFileName: "" },
            EmployeeId: $.trim($("#txtEmployeeId").val()),
            IsActive: statusVal === "Active"
        };


        const message = Id > 0 ? "User Updated Successfully" : "User Saved Successfully";

        isValid = validateAllFields(validationField, errorField);
        if (inputRequest.RoleId === 0 || inputRequest.RoleId === undefined) {
            $("#divroleid").show();
            isValid = false;
        }
        else {
            $("#divroleid").hide();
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

        const phoneRegex = /^\d{10}$/;

        let phoneNumber = inputRequest.Phone.replace(/\D/g, '');
        if (!phoneNumber) {
            $("#txtPhoneNumber").siblings(".error-messages").show().text("Please enter phone number.");
            isValid = false;
        } else if (!phoneRegex.test(phoneNumber)) {
            $("#txtPhoneNumber").siblings(".error-messages").show().text("phone number must be exactly 10 digits.");
            isValid = false;
        } else {
            $("#txtPhoneNumber").siblings(".error-messages").hide();
        }

        const name = $("#txtName").val().trim();
        const $nameError = $("#txtName").next(".error-messages");

        if (name === "")
        {
            $nameError.text("Please enter Name").show();
            isValid = false;
        } else if (!/^[a-zA-Z\s]+$/.test(name))
        {
            $nameError.text("Name should contain only letters").show();
            isValid = false;
        } else {
            $nameError.hide();
        }

        const city = $("#txtCity").val().trim();
        const $cityError = $("#txtCity").next(".error-messages");

        if (city === "")
        {
            $cityError.text("Please enter City").show();
            isValid = false;
        } else if (!/^[a-zA-Z\s]+$/.test(city)) {
            $cityError.text("City should contain only letters").show();
            isValid = false;
        } else {
            $cityError.hide();
        }


        //let passwordError = IsValidPasssword(passwordVal);
        //if (passwordError) {
        //    $("#passwordError").text(passwordError).removeClass("hidden");
        //    isValid = false;
        //} else {
        //    $("#passwordError").addClass("hidden");
        //}
        if (isValid) {
            callAjax("POST", "/user/update", JSON.stringify(inputRequest), function (result) {
                if (result.status) {
                    Swal.fire({
                        icon: "success",
                        title: message,
                        showConfirmButton: false,
                        timer: 1800
                    }).then(function () {
                        window.location.href = baseURLPath + "/user/list";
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
        sessionStorage.removeItem("user_searchKey");
        filterUserList(1);                      // refresh list with empty search
    }

    $(document).ready(function () {
        if ($("#tblPageList").length === 0) {
            return;
        }

        currentSortBy = $("#sortBy").val() || "";
        currentSortOrder = $("#sortOrder").val() || "";
        currentSearchKey = $("#searchInput").val().trim() || "";

        $("#SearchFields, #searchButton").off("click").on("click", handleUserSearch);

        $("#searchInput").off("input").on("input", function () {
            const val = $(this).val().trim();
            currentSearchKey = val;
            $("#clearSearchBtn").toggleClass("hidden", val === "");
        });

        $("#searchInput").off("keypress").on("keypress", function (e) {
            if (e.which === 13) {
                handleUserSearch();
                e.preventDefault();
            }
        });

        $("#clearSearchBtn").off("click").on("click", onClearSearch);

        $("#ddnFilterRole, #ddnFilterStatus").off("change").on("change", function () {
            const selectedStatus = $("#ddnFilterStatus").val();
            const selectedRole = $("#ddnFilterRole").val();
            sessionStorage.setItem("user_status", selectedStatus);
            sessionStorage.setItem("user_role", selectedRole);
            filterUserList(1);
            //$(this).addClass("hidden");

        });


        if ($("#searchInput").val().trim() !== "") {
            $("#clearSearchBtn").removeClass("hidden");
        }
        $("#txtPassword").on("blur", function () {
            const passwordError = IsValidPasssword($(this).val().trim());
            if (passwordError) {
                $("#passwordError").text(passwordError).removeClass("hidden");
            } else {
                $("#passwordError").addClass("hidden");
            }
        });

        const from = getQueryParam("from");

        if (from === "detail") {
            // Coming back from detail -> apply saved filters
            const savedSearch = sessionStorage.getItem("user_searchKey") || "";
            const savedStatus = sessionStorage.getItem("user_status") || "";
            const savedRole = sessionStorage.getItem("user_role") || "";

            $("#searchInput").val(savedSearch);
            $("#ddnFilterStatus").val(savedStatus);
            $("#ddnFilterRole").val(savedRole);

            currentSearchKey = savedSearch;

            $("#clearSearchBtn").toggleClass("hidden", savedSearch === "");

            initializeUserDataTable();
        } else {
            initializeUserDataTable();
        }
    });


    function togglePassword() {
        const passwordInput = document.getElementById('txtPassword');
        const eyeIcon = document.querySelector('#txtPassword + span i');

        if (!eyeIcon) return;

        if (passwordInput.type === 'password') {
            passwordInput.type = 'text';
            eyeIcon.classList.remove('bi-eye-slash');
            eyeIcon.classList.add('bi-eye');
        } else {
            passwordInput.type = 'password';
            eyeIcon.classList.remove('bi-eye');
            eyeIcon.classList.add('bi-eye-slash');
        }
    }
    function profilepicUploadCallBack(uploadResult) {
        if (!uploadResult || uploadResult.length === 0) return;

        // Update global profilePicData for saving
        profilePicData = {
            DisplayFileName: uploadResult[0].DisplayFileName || uploadResult[0].displayFileName,
            FileType: uploadResult[0].FileType || uploadResult[0].fileType,
            UniqueFileName: uploadResult[0].UniqueFileName || uploadResult[0].uniqueFileName,
            FileUrl: uploadResult[0].FileUrl || uploadResult[0].fileUrl
        };


        // Optional: store as attribute
        $("#imgProfilePic").attr("uploadeddata", JSON.stringify(profilePicData));
    }

    function removeProfilePic(fileName) {
        Swal.fire({
            title: "Are you sure you want to remove the ProfilePic?",
            confirmButtonText: 'Yes',
            denyButtonText: 'No',
            showCancelButton: true,
            showConfirmButton: true
        }).then((result) => {
            if (result.isConfirmed) {

                // Remove uploaded preview div
                $("#divUploadprofilepic").remove();

                // Reset file name text
                $("#fileName").text("No file chosen");

                // Clear file input
                $("#imgProfilePic").val("");

                // Update uploadeddata attribute
                let removed = $("#imgProfilePic").attr("uploadeddata");
                let removedData = removed ? JSON.parse(removed) : [];
                if (!Array.isArray(removedData)) {
                    removedData = [];
                }

                removedData.push(fileName);
                $("#imgProfilePic").attr("uploadeddata", removedData.join(","));
            }
            else {
                Swal.fire('Cancelled', "Your data is safe :)", 'error');
            }
        });
    }
    window.initializeUserDataTable = initializeUserDataTable;
    window.handleUserSearch = handleUserSearch;
    window.filterUserList = filterUserList;
    window.DeleteUser = DeleteUser;
    window.UserSave = UserSave;
    window.onClearSearch = onClearSearch;
    window.profilepicUploadCallBack = profilepicUploadCallBack;
    window.togglePassword = togglePassword;
    window.removeProfilePic = removeProfilePic;
})();   