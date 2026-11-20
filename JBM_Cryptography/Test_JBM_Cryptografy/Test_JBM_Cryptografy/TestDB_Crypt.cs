using JBMDatabase.UnitOfWork;
using Test_JBM_Cryptografy.BusinessClass;
using Test_JBM_Cryptografy.Context;

namespace Test_JBM_Cryptografy
{
    public class Tests
    {
        JBM_TestContext Context;
        public HistoryBusinessTest Business;
        public IUoW UoW;

        [SetUp]
        public void Setup()
        {
            GlobalTools.CreateUoW(JBMDatabase.Enum.DatabaseOptions.SqlServer);
            Context = GlobalTools.Context;
            UoW = GlobalTools.GetUoW();
            Business = new(UoW);
        }

        [TearDown]
        public void Teardown()
        {
            Context.Dispose();
        }

        [Test]
        public void Create_DB()
        {
            Context.Database.EnsureCreatedAsync();
            Assert.Pass();
        }

        [Test]
        public void Delete_DB()
        {
            Context.Database.EnsureDeletedAsync();
            Assert.Pass();
        }

        [Test]
        public void Test1()
        {
            //var users = new UserService(db);

            Assert.Pass();
        }
    }
}
