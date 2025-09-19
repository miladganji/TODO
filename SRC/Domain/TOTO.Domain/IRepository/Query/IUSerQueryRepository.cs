using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Query.Base;

namespace TOTO.Domain.IRepository.Query
{
    public interface IUSerQueryRepository:IQueryRepository<User>
    {
        Task<List<User>> GetAll();
        
        Task<User> GetUserByUserNamePassword(string UserName, string Password);
        Task<User> GetUserById(int id);

    }
}
