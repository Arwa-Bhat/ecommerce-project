
using EcommerceBusinessHub.Application.RRModels.Files;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IStorageService
{
    public interface IStorageService
    {
        Task<(string, string)> SaveFileAsync(IFormFile file);
        Task<IEnumerable<FileResponse>> SaveFilesAsync(IFormFileCollection file);
        Task<(string,string)> UpdateFileAsync(IFormFile file,string existingfilename);
        void  DeleteAsync(string filename);
        int   DeleteAsync(IEnumerable< string >filename);
    }
}
