using HR.BLJ.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace HR.BLJ.Infrastructure.Services
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IAppEnvironment _appEnv;

        public FileUploadService(IAppEnvironment appEnv)
        {
            _appEnv = appEnv;
        }

        public async Task<string> SaveFileAsync(IFormFile file, Guid userId, string subFolder = "BLJ")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            var folderPath = Path.Combine(_appEnv.WebRootPath, subFolder, userId.ToString());
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/{subFolder}/{userId}/{file.FileName}";
        }
    }
}
