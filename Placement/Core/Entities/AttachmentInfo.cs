using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Core.Entities
{
    public class AttachmentInfo
    {
        public List<IFormFile> Files { get; set; }
        public IFormFile File { get; set; }
        public string DisplayFileName { get; set; }
        public string FileType { get; set; }
        public string UniqueFileName { get; set; }
        public string FileUrl { get; set; }
        public string FileIcon { get; set; }
        public string Base64 { get; set; }

        public void SetFileIcon()
        {
            switch (FileType.ToLower())
            {
                case ".pdf":
                    FileIcon = "pdf.png";
                    break;
                case ".csv":
                    FileIcon = "csv.png";
                    break;
                case ".docx":
                case ".doc":
                    FileIcon = "docx.png";
                    break;
                case ".img":
                    FileIcon = "img.png";
                    break;
                case ".xls":
                case ".xlsx":
                    FileIcon = "xls.png";
                    break;
                case ".zip":
                    FileIcon = "zip.png";
                    break;
                case ".png":
                case ".jpg":
                case ".jpeg":
                case ".bmp":
                    FileIcon = "img.png";
                    break;
                default:
                    FileIcon = "unknown.png";
                    break;
            }
        }
    }
}
