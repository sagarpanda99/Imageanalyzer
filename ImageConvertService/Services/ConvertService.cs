using ImageConvertService.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageConvertService.Services
{
    public class ConvertService : IConvertService
    {
        public async Task<string> GetFile(IFormFile file)
        {
            var tempFilePath = Path.GetTempFileName();

            using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return tempFilePath;
        }
    }
}
