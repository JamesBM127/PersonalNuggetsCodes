using JBMDatabase;

namespace JBM_Cryptography
{
    public class CryptographyEntity : BaseHistoryEntity
    {
        public Guid UserId { get; set; }

        // Guarda apenas o hash (inclui salt e parâmetros internamente)
        public string PasswordHash { get; set; } = string.Empty;
    }
}
