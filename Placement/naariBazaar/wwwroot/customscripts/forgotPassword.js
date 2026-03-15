function validateEmail(validationField, errorField, event) {
    event.preventDefault();

    let isValid = true
    let txtEmail = "#email";

    let inputparams = {
        Email: $(txtEmail).val(),
        LoginType: "Web"

    };
    isValid = validateAllFields(validationField, errorField);
    if (isValid) {
        showLoader();
        callAjax("POST", "/sendotp", JSON.stringify(inputparams), function (result) {

            if (result.status === 2) {
                displayUnauthorized();
            }
            else if (result.status === 1) {
                console.log("response:", result);
                hideLoader();
                Swal.fire({
                    icon: "success",
                    title: "Your OTP Has Been Sent Successfully To Your Email",
                    showConfirmButton: false,
                    timer: 1800,
                }).then(function () {
                    $("#errorForgotPasswordMessage").hide();
                    window.location.href = baseURLPath + '/otpVerification';
                });
            }
            else if (result.status === 0) {
                hideLoader();
                $("#errorForgotPasswordMessage").html(result.originalMessage);
                $('#errorForgotPasswordMessage').show();
                $('#successForgotPasswordMessage').hide();
            }
        }, true);
    } else {
        $('#successForgotPasswordMessage').hide();
    }

    return false;
}

function verifyOTP(validationField, errorField, event) {
    event.preventDefault();

    let txtEmail = "#txtEmail";
    let isValid = true
    let txtOtp1 = "#otp1";
    let txtOtp2 = "#otp2";
    let txtOtp3 = "#otp3";
    let txtOtp4 = "#otp4";
    let txtOtp5 = "#otp5";
    let txtOtp6 = "#otp6";

    let inputparams = {
        Email: $(txtEmail).val(),
        OTP: $(txtOtp1).val() + $(txtOtp2).val() + $(txtOtp3).val() +
            $(txtOtp4).val() + $(txtOtp5).val() + $(txtOtp6).val(),
        LoginType: "Web"

    };



    isValid = validateAllFields(validationField, errorField);
    if (isValid) {
        showLoader();
        callAjax("POST", "/verifyotp", JSON.stringify(inputparams), function (result) {
            if (result.status === 2) {
                displayUnauthorized();
            }
            else if (result.status === 1) {
                hideLoader();
                Swal.fire({
                    icon: "success",
                    title: "Your OTP Has Been Verified Successfully",
                    showConfirmButton: false,
                    timer: 1800,
                }).then(function () {
                    $("#errorOTPMessage").hide();
                    window.location.href = baseURLPath + '/resetPassword';
                });
            }
            else if (result.status === 0) {
                hideLoader();
                $("#errorOTPMessage").html(result.originalMessage);
                $('#errorOTPMessage').show();
                $('#successOTPMessage').hide();

            }
        }, true);
    } else {
        $('#successOTPMessage').hide();
    }
    return false;
}

function resendOTP() {
    let email = $('#txtEmail').val();
    let inputparams = {
        Email: email,
        LoginType: "Web"

    };


    showLoader();
    callAjax("POST", "/resendotp", JSON.stringify(inputparams), function (result) {
        if (result.status === 2) {
            displayUnauthorized();
        }
        else if (result.status === 1) {
            hideLoader();
            Swal.fire({
                icon: "success",
                title: "Your OTP Has Resent Successfully",
                showConfirmButton: false,
                timer: 1800,
            }).then(function () {
                $("#errorOTPMessage").hide();
                window.location.href = '';
            });
        }
        else if (result.status === 0) {
            hideLoader();
            $("#errorOTPMessage").html(result.originalMessage);
            $('#errorOTPMessage').show();
            $('#successOTPMessage').hide();

        }
    }, true);
}


function validateResetPassword(validationField, errorField, event) {
    event.preventDefault();

    let password = $('#password').val();
    let confirmPassword = $('#confirmPassword').val();
    let confirmPasswordError = $("#confirmPasswordError");
    let email = $('#txtEmail').val();
    let isValid = true;


    let passwordError = $("#password").closest('.password-wrapper').find('.error-messages');
    if (password.length < 8)
    {
        passwordError.show().text("Password must be at least 8 characters");
        return false;
    }
    else
    {
        passwordError.hide();
    }
    let specialCharPattern = /[!@#$%^&*(),.?":{}|<>]/;
    if (!specialCharPattern.test(password))
    {
        passwordError.show().text("Password must contain at least one special character");
        return false;
    }
    else
    {
        passwordError.hide();
    }                                                                   

    if (password !== confirmPassword) {
        confirmPasswordError.show();
        return false;
    }

    let inputparams = {
        Email: email,
        Password: password,
        LoginType: "Web"


    };

    isValid = validateAllFields("field-validator", "error-messages");

    if (isValid) {
        showLoader();
        callAjax("POST", "/resetpassword", JSON.stringify(inputparams), function (result) {
            hideLoader();
            if (result.status === 2) {
                displayUnauthorized();
            } else if (result.status === 1) {
                Swal.fire({
                    icon: "success",
                    title: "Your Password Has Been Reset Successfully",
                    showConfirmButton: false,
                    timer: 1800,
                }).then(function () {
                    $("#errorResetPasswordMessage").hide();
                    window.location.href = baseURLPath + '/login';
                });
            } else {
                $("#errorResetPasswordMessage").html(result.originalMessage).show();
                $('#successResetPasswordMessage').hide();
            }
        }, true);
    } else {
        $('#successResetPasswordMessage').hide();
    }

    return false;
}

//Toggle Password
function toggleNewPassword() {
    const passwordInput = document.getElementById('password');
    const eyeIcon = document.querySelector('#toggleNewPassword i');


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

function toggleConfirmPassword() {
    const confirmInput = document.getElementById('confirmPassword');
    const eyeIcon = document.querySelector('#toggleConfirmPassword i');


    if (confirmInput.type === 'password') {
        confirmInput.type = 'text';
        eyeIcon.classList.remove('bi-eye-slash');
        eyeIcon.classList.add('bi-eye');
    } else {
        confirmInput.type = 'password';
        eyeIcon.classList.remove('bi-eye');
        eyeIcon.classList.add('bi-eye-slash');
    }
}




