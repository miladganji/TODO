using Auth;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Query.Auth;
using TOTO.Domain.IRepository.Query;

namespace TOTO.Application.Handler.Query
{
    public class AuthQueryHamdler:IRequestHandler<AuthQuery,JsonWebToken>
    {
        private readonly IjwtHamdler ijwtHamdler;
        private readonly IUSerQueryRepository uSerQueryRepository;

        public AuthQueryHamdler(IjwtHamdler ijwtHamdler, IUSerQueryRepository USerQueryRepository)
        {
            this.ijwtHamdler = ijwtHamdler;
            uSerQueryRepository = USerQueryRepository;
        }
        public async Task<JsonWebToken> Handle(AuthQuery request, CancellationToken cancellationToken)
        {
            var user =await uSerQueryRepository.GetUserByUserNamePassword(request.UserName,request.Password);
            if (user is not null)
            {
                var Token = ijwtHamdler.Create(1);
                return Token;
            }

            else
            {
                return null;
            }

               
        }
    }
}
