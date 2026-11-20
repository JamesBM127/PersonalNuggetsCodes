using JBM_Cryptography;
using JBM_Cryptography.Data;
using Microsoft.EntityFrameworkCore;

namespace Test_JBM_Cryptografy.Context
{
    public class JBM_TestContext : DbContext
    {
        public JBM_TestContext(DbContextOptions<JBM_TestContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.CryptographyEntityBuilder<CryptographyEntity>();
            modelBuilder.Entity<CryptographyEntity>(model =>
            {
                model.ToTable("Cryptography");
            });
        }
    }
}
