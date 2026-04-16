using Microsoft.EntityFrameworkCore;
using Code_First_Ara_Odev.Models;

namespace Code_First_Ara_Odev.Models
{
    public class UyeContext : DbContext
    {
        public UyeContext(DbContextOptions<UyeContext>options) : base(options)
        {
        }
        public DbSet<Uye> Uyeler { get; set; }
    }
}
