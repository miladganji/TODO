using Auth;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOTO.Application.Query.Auth
{
    public class AuthQuery:IRequest<JsonWebToken>
    {
        public  string UserName { get; set; }
        public  string Password { get; set; }
    }
}
