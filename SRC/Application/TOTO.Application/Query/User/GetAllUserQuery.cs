using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Dto.User;

namespace TOTO.Application.Query.User
{
    public class GetAllUserQuery:IRequest<List<GetAllUserDto>>
    {
    }
}
