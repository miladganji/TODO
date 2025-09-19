using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command.Base;

namespace TOTO.Domain.IRepository.Command
{
    public interface IToDoCommandRepository : ICommandRepository<ToDo>
    {
        Task<ToDo> GetToDoById(int Id);
    }
}
