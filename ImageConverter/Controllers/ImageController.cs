using ImageConvertService.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tesseract;

namespace ImageConverter.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly IConvertService _convertService;
        public ImageController(IConvertService convertService)
        {
            _convertService = convertService;
        }

        [HttpPost("convert")]
        public IActionResult ConvertImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            string tempFilePath = _convertService.GetFile(file).Result;

            try
            {
                using var engine = new TesseractEngine("./tessdata", "eng", EngineMode.TesseractAndLstm);
                using var img = Pix.LoadFromFile(tempFilePath);
                using var page = engine.Process(img);
                var text = page.GetText();

                System.IO.File.Delete(tempFilePath); // Clean up

                return Ok(new { extractedText = text });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"OCR failed: {ex.Message}");
            }            
        }
    }
}
