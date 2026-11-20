using JBMDatabase.Enum;
using JBMDatabase.UnitOfWork;

namespace Test_JBM_Cryptografy.Context
{
    public static class GlobalTools
    {
        public static string ConnectionString = "Server=.;Database=TEST_Cryptography;User Id=james;Password=sa123456;Encrypt=True;TrustServerCertificate=True;";

        public static JBM_TestContext Context;
        public static IUoW UoW;

        public static void CreateUoW(DatabaseOptions databaseOptions = DatabaseOptions.InMemoryDatabase)
        {
            Context = DB_Settings.GetAndCreateDbContext<JBM_TestContext>(databaseOptions, ConnectionString);
            UoW = new UoW(Context);
        }

        public static IUoW GetUoW()
        {
            return UoW;
        }
    }
}
