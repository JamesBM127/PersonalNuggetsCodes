using JBMDatabase.Business;
using JBMDatabase.UnitOfWork;

namespace Test_JBM_Cryptografy.BusinessClass
{
    public class HistoryBusinessTest : HistoryBusiness
    {
        public HistoryBusinessTest(IUoW uow) : base(uow)
        {
        }
    }
}
