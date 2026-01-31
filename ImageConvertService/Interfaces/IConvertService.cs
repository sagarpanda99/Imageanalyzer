using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageConvertService.Interfaces
{
    public interface IConvertService
    {
        Task<string> GetFile(IFormFile file);
    }
}
