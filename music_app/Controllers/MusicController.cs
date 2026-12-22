using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using music_app.Data;
using music_app.Models;
using music_app.Services;
using Microsoft.EntityFrameworkCore;

namespace music_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusicController : ControllerBase
    {

        private readonly AppDbContext _context;

        private readonly S3Service _s3;

        public MusicController(AppDbContext context, S3Service s3)

        {

            _context = context;

            _s3 = s3;

        }

        //api/music/upload        [HttpPost("upload")]

        public async Task<IActionResult> Upload(IFormFile file, string title, string artist, string genre)

        {

            var key = await _s3.UploadFileAsync(file);

            var song = new Song()

            {

                Title = title,

                Artist = artist,

                Genre = genre,

                FileName = file.FileName,

                FileSize = file.Length,

                S3Key = key,

                S3Url = _s3.GetFileUrl(key),

                UploadDate = DateTime.UtcNow

            };

            _context.Songs.Add(song);

            await _context.SaveChangesAsync();

            return Ok(song);

        }

        [HttpGet]

        public async Task<IActionResult> GetAll()

        {

            return Ok(await _context.Songs.ToListAsync());

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)

        {

            var song = await _context.Songs.FindAsync(id);

            if (song == null) return NotFound();

            await _s3.DeleteFileAsync(song.S3Key);

            _context.Songs.Remove(song);

            await _context.SaveChangesAsync();

            return NoContent();

        }

    }
}
