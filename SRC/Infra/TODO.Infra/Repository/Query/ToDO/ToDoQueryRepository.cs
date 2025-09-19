using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TODO.Infra.Data;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Query.Base;

namespace TODO.Infra.Repository.Query.ToDO
{
    public class ToDoQueryRepository : IToDoQueryREpository
    {
        private readonly ToDoDbContext dbcontext;

        public ToDoQueryRepository(ToDoDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public async Task<List<ToDo>> GetAll()
        {
            try
            {
                var list =await dbcontext.Tbl_ToDo.ToListAsync();
                return list;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
