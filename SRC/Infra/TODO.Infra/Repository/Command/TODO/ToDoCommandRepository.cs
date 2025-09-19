using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TODO.Infra.Data;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;

namespace TODO.Infra.Repository.Command.TODO
{
    public class ToDoCommandRepository : IToDoCommandRepository
    {

        private readonly ToDoDbContext dbcontext;

        public ToDoCommandRepository(ToDoDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public async Task<bool> Delete(ToDo entity)
        {
            try
            {
                var res = dbcontext.Tbl_ToDo.Remove(entity);
                await dbcontext.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        public async Task<ToDo> GetToDoById(int Id)
        {
            try
            {
                var result = await dbcontext.Tbl_ToDo.FirstOrDefaultAsync(a=>a.ID==Id);
                return result;
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        public async Task<bool> Insert(ToDo entity)
        {

            try
            {
                var resuser = await dbcontext.Tbl_ToDo.AddAsync(entity);
                var res = await dbcontext.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        public async Task<bool> Update(ToDo entity)
        {
            try
            {
                dbcontext.Tbl_ToDo.Update(entity);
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
