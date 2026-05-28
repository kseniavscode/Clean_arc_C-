using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.FileAccess.Abstractions
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(Stream imageData, string fileName);
        string GetImagePath(string fileName);
        bool ImageExists(string fileName);
        void DeleteImage(string fileName);

    }
}
