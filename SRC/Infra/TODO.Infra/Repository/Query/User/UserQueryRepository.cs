using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TODO.Infra.Data;
using TOTO.Domain.IRepository.Query;

namespace TODO.Infra.Repository.Query.User
{
    public class UserQueryRepository : IUSerQueryRepository
    {
        private readonly ToDoDbContext dbcontext;

        public UserQueryRepository(ToDoDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public async Task<List<TOTO.Domain.Entities.User>> GetAll()
        {
            var users =await dbcontext.Tbl_User.ToListAsync();
            return users;
        }

        public async Task<TOTO.Domain.Entities.User> GetUserById(int id)
        {
           
                try
                {
                    var user = await dbcontext.Tbl_User.FirstOrDefaultAsync(a => a.ID == id);
                    return user;
                }
                catch (Exception e)
                {

                    throw e;
                }

            
            }

        public async Task<TOTO.Domain.Entities.User> GetUserByUserNamePassword(string UserName, string Password)
        {
            try
            {
                var user = await dbcontext.Tbl_User.FirstOrDefaultAsync(a => a.UserName == UserName & a.Password == Password);
                return user;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
