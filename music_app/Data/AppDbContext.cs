using Microsoft.EntityFrameworkCore;
using music_app.Models;

namespace music_app.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)

    {

        public DbSet<Song> Songs => Set<Song>();

    }
}
