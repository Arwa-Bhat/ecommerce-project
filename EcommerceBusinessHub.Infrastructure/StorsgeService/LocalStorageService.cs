using EcommerceBusinessHub.Application.Abstraction.IStorageService;
using EcommerceBusinessHub.Application.RRModels.Files;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Infrastructure.StorsgeService
{
    public class LocalStorageService(string webRootPath) : IStorageService
    {
        #region
        public string GetPhysicalPath => Path.Combine(webRootPath, "Files");
        public string GetVirtualPath(string fileName) => "/Files/" + fileName;
        #endregion
        public async Task<(string, string)> SaveFileAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName);
            var newFileName = string.Concat(Guid.CreateVersion7().ToString(), extension);

            if (!Directory.Exists(GetPhysicalPath))
            {
                Directory.CreateDirectory(GetPhysicalPath);
            }
            var abspath = Path.Combine(GetPhysicalPath, newFileName);
            FileStream fileStream = new FileStream(abspath, FileMode.Create);
            await file.CopyToAsync(fileStream);

            var virtualpath = GetVirtualPath(newFileName);
            return (virtualpath, newFileName);
        }

        public async Task<IEnumerable<FileResponse>> SaveFilesAsync(IFormFileCollection file)
        {
            List<FileResponse> fileResponses = new List<FileResponse>();
            foreach (var item in file)
            {
                (string filepath, string filename) = await SaveFileAsync(item);
                fileResponses.Add(new FileResponse
                {
                    FilePath = filepath,
                    FileName = filename,
                });
            }
            return fileResponses;
        }
        public void DeleteAsync(string filename)
        {
            var filepath = Path.Combine(GetPhysicalPath, filename);
            File.Delete(filepath);
        }

        public int DeleteAsync(IEnumerable<string> filename)
        {
            int totalfiledel = 0;
            foreach (var item in filename)
            {
                var filepath = Path.Combine(GetPhysicalPath, item);
                File.Delete(filepath);
                totalfiledel++;
            }
            return totalfiledel;
        }



        public async Task<(string, string)> UpdateFileAsync(IFormFile file, string existingfilename)
        {
            if (existingfilename is not null)
            {
                DeleteAsync(existingfilename);

            }

            return await SaveFileAsync(file);
        }
    }
}
