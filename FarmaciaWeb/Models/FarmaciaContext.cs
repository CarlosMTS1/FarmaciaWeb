using Microsoft.EntityFrameworkCore;

namespace FarmaciaWeb.Models
{
    public class FarmaciaContext : DbContext
    {
        public FarmaciaContext(DbContextOptions<FarmaciaContext> options) : base(options) { }

        public DbSet<Medicamento> Medicamentos { get; set; }
    }
}