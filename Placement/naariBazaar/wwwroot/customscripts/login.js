function togglePassword() {
    const passwordInput = document.getElementById('password');
    const eyeIcon = document.querySelector('.eye-icon i');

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

function validate(validationField, errorField, event) {
    event.preventDefault();

    const txtEmail = "#email";
    const txtPassword = "#password";

    const inputparams = {
        Email: $(txtEmail).val(),
        Password: $(txtPassword).val(),
        LoginType: "Web"
    }

    const isValid = validateAllFields(validationField, errorField);

    if (isValid) {
        showLoader();

        callAjax("POST", "/authenticate", JSON.stringify(inputparams), function (result) {
            hideLoader();

            if (result.status === 2) {
                displayUnauthorized();
            }
            else if (result.status === 1) {
                Swal.fire({
                    icon: "success",
                    title: "Login Successfully",
                    showConfirmButton: false,
                    timer: 1800,
                }).then(function () {
                    $('#submitErrorMessage').hide();
                    sessionStorage.setItem("isFirstLoad", "true");
                    window.location.href = baseURLPath + "/dashboard";
                });
            }
            else if (result.status === 0) {
                // Server returned invalid
                if (result.originalMessage == "No Internet Connection") {
                    Swal.fire({
                        icon: "error",
                        title: "No Internet Connection",
                        text: "Please check your network and try again."
                    });
                }
                else {
                    $('#submitErrorMessage').html(result.originalMessage).show();
                    $('#submitSuccessMessage').hide();
                }
                validateAllFields(validationField, errorField);
            }
        }, true);
    } else {
        $('#submitSuccessMessage').hide();
    }

    return false;
}
