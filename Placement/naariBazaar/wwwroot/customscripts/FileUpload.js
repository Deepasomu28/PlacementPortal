function uploadfile(value, callback) {
    let myfile = "";
    let type = "";
    if (value == "Attachment") {
        myfile = document.getElementById('Attachmentupload');
        type = "Attachment";
    } else if (value == "profilepic") {
        myfile = document.getElementById('imgProfilePic');
        type = "ProfilePic";
    } else if (value == "productimage") {
        myfile = document.getElementById('imgProductImage');
        type = "ProductImage";
    } else if (value == "logo") {
        myfile = document.getElementById('imgLogo');
        type = "Logo";
    } else if (value == "licenseimage") {
        myfile = document.getElementById('imgLicenseImage');
        type = "LicenseImage";
    } else if (value == "video") {
        myfile = document.getElementById('videoupload');
        type = "video";
    }
  


    if (myfile && myfile.files.length > 0) {
        if (type == "LicenseImage" || type == "Logo" || type == "ProductImage" || type == "ProfilePic" || type == "Attachment") {
            // File type validation
            const allowedExtensions = ["jpg", "jpeg", "png"]; // Allowed extensions
            const invalidFiles = Array.from(myfile.files).filter(file => {
                const extension = file.name.split('.').pop().toLowerCase();
                return !allowedExtensions.includes(extension);
            });

            if (invalidFiles.length > 0) {
                Swal.fire('Error', "Invalid file type. Please upload images only (jpg, jpeg, png).", 'error');
                return;
            }
        } else if (type == "video") {
            // File type validation for videos
            const allowedVideoExtensions = ["mp4", "avi", "mov"]; // Allowed extensions for videos
            const invalidVideoFiles = Array.from(myfile.files).filter(file => {
                const extension = file.name.split('.').pop().toLowerCase();
                return !allowedVideoExtensions.includes(extension);
            });

            if (invalidVideoFiles.length > 0) {
                Swal.fire('Error', "Invalid file type. Please upload videos only (mp4, avi, mov).", 'error');
                return;
            }
        } else {
            Swal.fire('Error', "Invalid type specified.", 'error');
        }

        let formData = new FormData();

        const compressImage = (file) => {
            return new Promise((resolve, reject) => {
                const reader = new FileReader();
                reader.onload = (event) => {
                    const img = new Image();
                    img.src = event.target.result;
                    img.onload = () => {
                        const canvas = document.createElement('canvas');
                        const ctx = canvas.getContext('2d');
                        const maxWidth = 1024; // Set max width
                        const maxHeight = 1024; // Set max height
                        let width = img.width;
                        let height = img.height;

                        if (width > maxWidth || height > maxHeight) {
                            if (width > height) {
                                height *= maxWidth / width;
                                width = maxWidth;
                            } else {
                                width *= maxHeight / height;
                                height = maxHeight;
                            }
                        }

                        canvas.width = width;
                        canvas.height = height;
                        ctx.drawImage(img, 0, 0, width, height);

                        canvas.toBlob(
                            (blob) => {
                                resolve(new File([blob], file.name, {
                                    type: file.type,
                                    lastModified: Date.now(),
                                }));
                            },
                            file.type,
                            0.7 // Compression quality (0.7 = 70%)
                        );
                    };
                };
                reader.onerror = (err) => reject(err);
                reader.readAsDataURL(file);
            });
        };

        const compressVideo = (file) => {
            // Define the maximum allowed size (e.g., 22 MB)
            const maxFileSize = 22 * 1024 * 1024; // 22 MB in bytes

            return new Promise((resolve, reject) => {
                if (file.size > maxFileSize) {
                    hideLoader();
                    Swal.fire('Error', "Video size exceeds the maximum limit of 20 MB. Please upload a smaller file.", 'error');
                    reject(new Error(`File size exceeds ${maxFileSize / (1024 * 1024)} MB.`));
                    return;
                }

                // If the file is within the size limit, proceed (no compression logic yet)
                resolve(file);
            });
        };


        const processFiles = async () => {
            showLoader();
            const processedFiles = [];
            for (const file of myfile.files) {
                let processedFile;
                if (type === "video") {
                    processedFile = await compressVideo(file); // Use video compressor
                } else {
                    processedFile = await compressImage(file); // Use image compressor
                }
                processedFiles.push(processedFile);
            }

            if (type === "video" ||type === "Attachment") {
                processedFiles.forEach(file => formData.append('Files', file));
            } else {
                formData.append('File', processedFiles[0]);
            }

            formData.append('FileType', type);
            apiUrl = baseURLPath + '/file/upload';

            // Perform the AJAX request
            $.ajax({
                url: apiUrl,
                type: "POST",
                contentType: false,
                processData: false,
                data: formData,
                mimeType: "multipart/form-data",
                success: function (result) {
                    hideLoader();
                    let dt = $.parseJSON(result);
                    if (dt.status === 2) {
                        displayUnauthorized();
                    } else if (dt.status === 1) {
                        if (type === "Attachment") {
                            uniquedocumentfilename = dt.data.uniqueFileName;
                            documentfilename = dt.data.displayFileName;
                            Swal.fire({
                                icon: "success",
                                title: "File uploaded successfully",
                                showConfirmButton: false,
                                timer: 1800,
                            });
                        }
                        if (callback !== undefined) {
                            callback(dt.data);
                        }
                    } else if (dt.status === 0) {
                        Swal.fire('Error', dt.message, 'error');
                    }
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
        };

        processFiles();
    } else {
        Swal.fire('Error', "Please choose the file to upload", 'error');
    }
}
