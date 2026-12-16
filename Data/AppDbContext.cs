using Microsoft.EntityFrameworkCore;
using PetMatch.Models;

namespace PetMatch.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Ong> Ongs { get; set; }
        public DbSet<Animal> Animais { get; set; }
    }
}