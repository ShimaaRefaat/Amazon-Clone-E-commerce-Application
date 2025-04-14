using project.Models;

namespace project.Interfaces
{
    public interface IUserRepository : IGenericRepository<ApplicationUser>
    {
        Task<ApplicationUser> GetByIdAsync(string id);
    }
}
