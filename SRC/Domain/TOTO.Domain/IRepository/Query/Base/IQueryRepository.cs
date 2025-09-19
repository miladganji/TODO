using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities;

namespace TOTO.Domain.IRepository.Query.Base
{
    public interface IQueryRepository<in T> where T : class
    {
        
    }
}
