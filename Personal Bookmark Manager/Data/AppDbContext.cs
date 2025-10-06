using Microsoft.EntityFrameworkCore;
using Personal_Bookmark_Manager.Model;

namespace Personal_Bookmark_Manager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Bookmark> Bookmarks { get; set; }
    }

}
