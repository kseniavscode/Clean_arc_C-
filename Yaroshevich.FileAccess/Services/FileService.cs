using System;
using System.Collections.Generic;
using System.Text;
using Yaroshevich.FileAccess.Abstractions;

namespace Yaroshevich.FileAccess.Services
{
    public class FileService : IFileService
    {
        private readonly string _imagesFolder;

        public FileService()
        {
            _imagesFolder = Path.Combine(FileSystem.AppDataDirectory, "Images");

            if (!Directory.Exists(_imagesFolder))
            {
                Directory.CreateDirectory(_imagesFolder);
            }
        }
        public async Task<string> SaveImageAsync(Stream imageData, string fileName)
        {
            var path = GetImagePath(fileName);

            using var fileStream = File.Create(path);           
            await imageData.CopyToAsync(fileStream);

            return path;
        }
        public string GetImagePath(string fileName)
        {
            return Path.Combine(_imagesFolder, fileName);
        }
        public bool ImageExists(string fileName) 
        { 
            return File.Exists(GetImagePath(fileName));
        }

        public void DeleteImage(string fileName)
        {
            var path = Path.Combine(_imagesFolder, fileName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
