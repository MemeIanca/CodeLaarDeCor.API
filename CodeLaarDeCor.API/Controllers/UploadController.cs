using CodeLaarDeCor.API.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CodeLaarDeCor.API.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public UploadController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] UploadRequestViewModel request)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
                return BadRequest("Arquivo não informado");

            var uploadsFolder = Path.Combine(_environment.ContentRootPath, "Uploads");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = Path.GetFileName(file.FileName);

            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var fileStream = System.IO.File.Create(filePath);

            await file.CopyToAsync(fileStream);

            var relativePath = $"Uploads/{fileName}";

            return Ok(new
            {
                CaminhoImagem = relativePath
            });

        }
    }
}
