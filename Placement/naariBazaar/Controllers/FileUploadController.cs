using Core.Entities;
using Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using naariBazaar.Helper;
using naariBazaar.Constants;
using naariBazaar.Models;
using BlueMormonResort.Controllers;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using naariBazaar.Controllers;

namespace BlueMormonResort.Controllers
{
    public class FileUploadController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;

        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }
        private readonly string wwwFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        public FileUploadController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
            GlobalData globalInfo, IOptions<JwtSetting> jwtConfig, IOptions<LogInfo> logSetting,
            ICompositeViewEngine viewEngineConfig)
            : base(configuration, httpClient, viewEngineConfig, logSetting, jwtConfig, sessionManager)
        {
            _configuration = configuration;
            globalValue = globalInfo;
            _jwtConfig = jwtConfig.Value;
            sessionData = sessionManager;
        }

        [HttpPost]
        [Route("file/upload")]
        public async Task<IActionResult> UploadFile(AttachmentInfo model)
        {
            ResultInfo result = new ResultInfo();

            // AWS S3 Configuration
            string bucketName = "frugalnova-images";
            string s3FolderPath = "blue-mormon/images/";
            string awsAccessKey = "AKIATQ7GX5R6TZZYTJQB";
            string awsSecretKey = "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";
            string region = "ap-south-1";

            var s3Client = new AmazonS3Client(awsAccessKey, awsSecretKey, RegionEndpoint.GetBySystemName(region));

            List<AttachmentInfo> uploadedFiles = new List<AttachmentInfo>();

            // Handle multiple file uploads
            if (model.Files != null && model.Files.Count > 0)
            {
                foreach (var file in model.Files)
                {
                    var attachment = await UploadToS3(s3Client, bucketName, s3FolderPath, file);
                    if (attachment != null) uploadedFiles.Add(attachment);
                }
            }
            // Handle single file upload
            else if (model.File != null)
            {
                var attachment = await UploadToS3(s3Client, bucketName, s3FolderPath, model.File);
                if (attachment != null) uploadedFiles.Add(attachment);
            }
            else
            {
                result.Status = ResultStatus.Error;
                result.DisplayMessage = "Please choose a file to upload.";
                return Json(result);
            }

            result.Status = ResultStatus.Success;
            result.Data = uploadedFiles;
            return Json(result);
        }

        // Helper method to upload a file to S3
        private async Task<AttachmentInfo> UploadToS3(AmazonS3Client s3Client, string bucketName, string s3FolderPath, IFormFile file)
        {
            try
            {
                string fileExtension = Path.GetExtension(file.FileName);
                string uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                string s3Key = $"{s3FolderPath}{uniqueFileName}";

                using (var newMemoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(newMemoryStream);

                    var request = new PutObjectRequest
                    {
                        BucketName = bucketName,
                        Key = s3Key,
                        InputStream = newMemoryStream,
                        ContentType = file.ContentType,
                        //CannedACL = S3CannedACL.PublicRead // Makes file publicly accessible
                    };

                    await s3Client.PutObjectAsync(request);
                }

                // Construct the public URL
                string fileUrl = $"https://{bucketName}.s3.ap-south-1.amazonaws.com/{s3Key}";

                return new AttachmentInfo
                {
                    DisplayFileName = file.FileName,
                    UniqueFileName = uniqueFileName,
                    FileType = fileExtension,
                    FileUrl = fileUrl
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error uploading file to S3: " + ex.Message);
                return null;
            }
        }

        [HttpPost]
        [Route("file/delete")]
        public async Task<IActionResult> RemoveFile(string filename, string type)
        {
            ResultInfo result = new ResultInfo();

            string folderPath = Path.Combine(wwwFilePath, "Uploads/" + type);

            string filePath = Path.Combine(folderPath, filename);
            FileInfo file = new FileInfo(filePath);
            if (file.Exists)
            {
                file.Delete();
            }
            result.Status = ResultStatus.Success;
            result.DisplayMessage = "File removed successfully";
            return Json(result);
        }
    }
}
