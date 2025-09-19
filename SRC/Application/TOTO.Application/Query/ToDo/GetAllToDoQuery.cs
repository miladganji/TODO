using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities;

namespace TOTO.Application.Query.ToDo
{
    public class GetAllToDoQuery:IRequest<List<Domain.Entities.ToDo>>
    {

    }
}
