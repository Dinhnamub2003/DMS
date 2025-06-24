using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CloudinaryDotNet;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using CloudinaryDotNet.Actions;


public class CloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IConfiguration config)
        {
            var account = new Account(
                config["Cloudinary:CloudName"],
                config["Cloudinary:ApiKey"],
                config["Cloudinary:ApiSecret"]
            );

            _cloudinary = new Cloudinary(account);
        }

    public List<string> UploadMediaFiles(List<IFormFile> mediaFiles)
    {
        var mediaUrls = new List<string>();

        foreach (var file in mediaFiles)
        {
            var filePath = Path.Combine(Path.GetTempPath(), file.FileName);

            // Lưu tệp vào tạm thời trên hệ thống
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // Upload ảnh/video lên Cloudinary
            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(filePath)
            };

            var uploadResult = _cloudinary.Upload(uploadParams);
            mediaUrls.Add(uploadResult?.Url?.ToString());  // Thêm URL vào danh sách
        }

        return mediaUrls;
    }





    //public string UploadMediaFile(IFormFile mediaFile)
    //{
    //    var filePath = Path.Combine(Path.GetTempPath(), mediaFile.FileName);

    //    // Lưu tệp vào tạm thời trên hệ thống
    //    using (var stream = new FileStream(filePath, FileMode.Create))
    //    {
    //        mediaFile.CopyTo(stream);
    //    }

    //    // Upload ảnh/video lên Cloudinary
    //    var uploadParams = new ImageUploadParams()
    //    {
    //        File = new FileDescription(filePath)
    //    };

    //    var uploadResult = _cloudinary.Upload(uploadParams);
    //    return uploadResult?.Url?.ToString();  // Trả về URL của file đã upload
    //}

    public string UploadMediaFile(IFormFile mediaFile)
    {
        // Tạo tên file duy nhất sử dụng GUID
        var uniqueFileName = $"{Guid.NewGuid()}_{mediaFile.FileName}";
        var filePath = Path.Combine(Path.GetTempPath(), uniqueFileName);

        try
        {
            // Lưu tệp vào tạm thời trên hệ thống
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                mediaFile.CopyTo(stream);
            }

            // Upload ảnh lên Cloudinary
            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(filePath)
            };

            var uploadResult = _cloudinary.Upload(uploadParams);
            return uploadResult?.Url?.ToString();  // Trả về URL của file đã upload
        }
        finally
        {
            // Xóa file khỏi thư mục tạm thời sau khi upload xong
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }





}


