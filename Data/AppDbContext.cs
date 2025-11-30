using GerenciamentoDeMedicamentos.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeMedicamentos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Medicamento> Medicamentos {get; set;}
    }
}