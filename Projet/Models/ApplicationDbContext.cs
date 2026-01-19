using Microsoft.EntityFrameworkCore;
using Projet.Models;

namespace Projet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Job> Jobs { get; set; }
        public DbSet<Candidat> Candidats { get; set; }
    }
}
