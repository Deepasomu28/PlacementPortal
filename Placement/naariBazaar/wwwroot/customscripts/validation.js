const validationRules = getValidationRules();
const isFieldHighlightEnabled = true;
//if (typeof validationRules === "undefined") {
//    var validationRules = getValidationRules();
//}
//if (typeof isFieldHighlightEnabled === "undefined") {
//    var isFieldHighlightEnabled = true;
//}

function getValidationRules() {
    return {
        required: {
            validate: value => value.trim() !== '',
            message: 'This field is required'
        },
        fileRequired: (oldValue) => ({
            validate: value => {
                return (value.length > 0 || oldValue.length > 0);
            },
            message: `This field is required`
        }),
        numeric: {
            validate: value => {
                if (value.trim() != "") {
                    return !isNaN(value) && isFinite(value);
                }
                else {
                    return true;
                }
            },
            message: 'This field must be a valid number'
        },
        date: {
            validate: value => {
                if (value.trim() != "") {
                    return /^\d{4}-\d{2}-\d{2}$/.test(value);
                }
                else {
                    return true;
                }
            },
            message: 'This field must be a valid date (YYYY-MM-DD)'
        },
        between: (min, max) => ({
            validate: value => {
                if (value.trim() != "") {
                    return value >= min && value <= max;
                }
                else {
                    return true;
                }
            },
            message: `This field must be between ${min} and ${max}`
        }),
        condition: (symbol, comparisonValue) => ({
            validate: value => {
                if (value.trim() != "") {
                    return eval(`${value} ${symbol} ${comparisonValue}`);
                }
                else {
                    return true;
                }
            },
            message: `This field must be ${symbol} ${comparisonValue}`
        }),
        pincode: {
            validate: value => {
                if (value.trim() != "") {
                    return /^[0-9]{6}$|^[0-9]{5}(?:-[0-9]{4})?$/.test(value);
                }
                else {
                    return true;
                }
            },
            message: 'Please enter a valid pincode'
        },
        file: (allowedExtensions, maxSizeMB) => ({
            validate: file => {
                for (var fileIndex = 0; fileIndex < file.length; fileIndex++) {
                    let fileData = file[fileIndex];
                    if (!fileData || !fileData.name) return false;
                    const fileExtension = fileData.name.split('.').pop().toLowerCase();
                    const fileSizeMB = fileData.size / 1024 / 1024;
                    return allowedExtensions.includes(fileExtension) && fileSizeMB <= maxSizeMB;
                }
                return true;
            },
            message: `Allowed file extensions: ${allowedExtensions.join(', ')}. Max size: ${maxSizeMB} MB`
        }),
        name: {
            validate: value => {
                if (value.trim() != "") {
                    return /^[a-zA-Z]+(?:[\s'-][a-zA-Z]+)*$/.test(value);
                }
                else {
                    return true;
                }
            },
            message: 'This field must be a valid name'
        },
        email: {
            validate: value => {
                if (value.trim() != "") {
                    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);
                }
                else {
                    return true;
                }
            },
            message: 'Please enter a valid email address in abc@abc.com formate'
        },
        url: {
            validate: value => {
                if (value.trim() != "") {
                    const urlPattern = /^(https?:\/\/)?([\w.]+)\.([a-z]{2,})(\/[^\s]*)?$/i;
                    return urlPattern.test(value);
                }
                else {
                    return true;
                }
            },
            message: 'Please enter a valid URL'
        },
        phone: {
            validate: value => {
                if (value.trim() != "") {
                    return /^\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$/.test(value);
                }
                else {
                    return true;
                }
            },
            message: 'Please enter a valid phone number in (000)-000-0000 formate'
        }
    };
}

function validateField(value, rules) {
    for (let rule of rules) {
        if (!rule.validate(value)) {
            return rule.message;
        }
    }
    return null;
}


function validateAllFields(validateClassName, errorClassName) {
    //console.log("inside js")
    let isValid = true;
    let firstInvalidField = null;

    $("." + validateClassName).each(function () {
        const $field = $(this);
        let currentFormFieldRules = [];

        let value = $.trim($field.val());
        let resultCallBack = null;

        const callbackName = $field.data('validation-callback');
        if (callbackName != undefined && callbackName) {
            if (typeof window[callbackName] === 'function') {
                resultCallBack = window[callbackName];
            }
        }

        if ($field.data('validation-required')) {
            //currentFormFieldRules.push(validationRules.required);
            const customMessage = $field.data('validation-required-message') || validationRules.required.message;
            currentFormFieldRules.push({
                validate: value => value.trim() !== '',
                message: customMessage
            });
        }
        if ($field.data('validation-filerequired')) {
            const oldValueAttribute = $field.data('old-value-attr');
            let oldValue = $field.attr(oldValueAttribute);
            currentFormFieldRules.push(validationRules.fileRequired(oldValue));
        }

        if ($field.data('validation-name')) {
            currentFormFieldRules.push(validationRules.name);
        }

        if ($field.data('validation-email')) {
            currentFormFieldRules.push(validationRules.email);
        }

        if ($field.data('validation-url')) {
            currentFormFieldRules.push(validationRules.url);
        }

        if ($field.data('validation-phone')) {
            currentFormFieldRules.push(validationRules.phone);
        }

        if ($field.data('validation-numeric')) {
            currentFormFieldRules.push(validationRules.numeric);
        }
        if ($field.data('validation-date')) {
            currentFormFieldRules.push(validationRules.date);
        }
        if ($field.data('validation-between')) {
            const min = $field.data('min');
            const max = $field.data('max');
            currentFormFieldRules.push(validationRules.between(min, max));
        }
        if ($field.data('validation-condition')) {
            const symbol = $field.data('symbol');
            const comparisonValue = $field.data('comparison-value');
            currentFormFieldRules.push(validationRules.condition(symbol, comparisonValue));
        }
        if ($field.data('validation-pincode')) {
            currentFormFieldRules.push(validationRules.pincode);
        }
        if ($field.data('validation-file')) {
            const allowedExtensions = $field.data('allowed-extensions').split(',');
            const maxSizeMB = $field.data('max-size');
            value = $field[0].files;
            currentFormFieldRules.push(validationRules.file(allowedExtensions, maxSizeMB));
        }

        let message = validateField(value, currentFormFieldRules);

        if (message) {
            isValid = false;
            if (errorClassName == 'error-messages') {
               
                if (message == "This field is required") {
                    $field.closest('.text-start').find("." + errorClassName).show();
                }
                else {
                    $field.closest('.text-start').find("." + errorClassName).text(message).show();
                }
            }
           
                if (!firstInvalidField) {
                firstInvalidField = $field;
            }
        } else {
            if (errorClassName == 'error-messages') {
                $field.closest('.text-start').find("." + errorClassName).text("").hide();
            }
            else {
                $field.closest('.text-start').find("." + errorClassName).text("").hide();
            }
            highlightFields($field, true); 
        }

       

        if (isFieldHighlightEnabled) {
            if (message != null) {
                highlightFields($field, message === null); 
            }
        }


        if (resultCallBack != null) {
            resultCallBack($field, true);
        }
    });

    if (isValid) {
        return true;
    } else {
        firstInvalidField.focus();
        return false;
    }
}

function highlightFields($field, isValid) {
    //console.log("field name ", $field, " is valid ", isValid)
    if (!isValid) {
        $field.css('border', '1px solid red');
    } else {
        $field.css('border', '1px solid green');
    }
}
