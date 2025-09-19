using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TODO.Infra.Data;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;

namespace TODO.Infra.Repository.Command.User
{
    public class UserCommandRepository : IUserCommandRepository
    {
        private readonly ToDoDbContext dbcontext;

        public UserCommandRepository(ToDoDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public async  Task<bool> Delete(TOTO.Domain.Entities.User entity)
        {
            try
            {
                var res =  dbcontext.Tbl_User.Remove(entity);
                await dbcontext.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        public async Task<bool> Insert(TOTO.Domain.Entities.User entity)
        {
            try
            {
               var resuser= await dbcontext.Tbl_User.AddAsync(entity);
               var res=  await dbcontext.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        public async Task<bool> Update(TOTO.Domain.Entities.User entity)
        {
            try
            {
                dbcontext.Tbl_User.Update(entity);
                var res = await dbcontext.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
