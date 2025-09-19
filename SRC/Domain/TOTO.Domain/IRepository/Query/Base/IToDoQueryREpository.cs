using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities;

namespace TOTO.Domain.IRepository.Query.Base
{
    public interface IToDoQueryREpository:IQueryRepository<ToDo>
    {
        Task<List<ToDo>> GetAll();

    }
}
