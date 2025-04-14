using Microsoft.EntityFrameworkCore;
using project.Interfaces;
using project.Models;

namespace project.Repository
{
    public class UserRepository : GenericRepository<ApplicationUser>, IUserRepository
    {
        public UserRepository(AmazonCloneDBContext _amazon) : base(_amazon)
        {
        }

        public async Task<ApplicationUser> GetByIdAsync(string id)
        {
            return await amazon.Users.FirstOrDefaultAsync(x => x.Id == id);
        }

    }
}
