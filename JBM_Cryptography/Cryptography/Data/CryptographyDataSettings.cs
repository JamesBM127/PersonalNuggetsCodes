using JBMDatabase.Data.DataSettings;
using Microsoft.EntityFrameworkCore;

namespace JBM_Cryptography.Data
{
    public static class CryptographyDataSettings
    {
        public static void CryptographyEntityBuilder<TEntity>(this ModelBuilder modelBuilder) where TEntity : CryptographyEntity
        {
            modelBuilder.BaseHistoryEntityBuilder<TEntity>();

            modelBuilder.Entity<TEntity>(model =>
            {
                model.ToTable("Cryptography");

                model.Property(x => x.UserId)
                     .HasColumnOrder(1)
                     .IsRequired(true);

                model.Property(x => x.PasswordHash)
                     .HasColumnOrder(2)
                     .IsRequired(true);
            });
        }
    }
}
