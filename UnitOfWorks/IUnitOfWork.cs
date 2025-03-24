using System.Threading.Tasks;

namespace project.UnitOfWorks
{
    public interface IUnitOfWork
    {
        Task<int> CompleteAsync(); // ✅ تعريف صحيح للميثود بدون جسم
    }
}
