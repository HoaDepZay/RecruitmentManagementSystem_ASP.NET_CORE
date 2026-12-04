using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
    [AllowAnonymous]
    public class MediaController : Controller
    {
        private readonly IStorageService _storageService;
        private static readonly string[] AllowedPrefixes = { "logos/", "avatars/", "licenses/" };

        public MediaController(IStorageService storageService)
        {
            _storageService = storageService;
        }

        [HttpGet("/media/{*objectName}")]
        public async Task<IActionResult> Get(string objectName)
        {
            if (string.IsNullOrWhiteSpace(objectName) || objectName.Contains(".."))
            {
                return BadRequest();
            }

            var normalized = objectName.TrimStart('/');
            bool isAllowed = false;
            foreach (var prefix in AllowedPrefixes)
            {
                if (normalized.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    isAllowed = true;
                    break;
                }
            }

            if (!isAllowed)
            {
                return Forbid();
            }

            try
            {
                var stream = await _storageService.GetFileStreamAsync(normalized);
                var ext = Path.GetExtension(normalized).ToLowerInvariant();
                var contentType = ext switch
                {
                    ".png" => "image/png",
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".webp" => "image/webp",
                    ".svg" => "image/svg+xml",
                    ".gif" => "image/gif",
                    ".pdf" => "application/pdf",
                    _ => "application/octet-stream"
                };

                Response.Headers["Cache-Control"] = "public, max-age=86400";
                return File(stream, contentType);
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
