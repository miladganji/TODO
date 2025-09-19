using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Command.User;
using TOTO.Domain.IRepository.Command;
using TOTO.Domain.IRepository.Query;

namespace TOTO.Application.Handler.Command.User
{
    public class DeletUserCommandHandler : IRequestHandler<DeletUserCommand, bool>
    {
        private readonly IUserCommandRepository userCommandRepository;
        private readonly IUSerQueryRepository uSerQueryRepository;

        public DeletUserCommandHandler(IUserCommandRepository userCommandRepository,IUSerQueryRepository uSerQueryRepository)
        {
            this.userCommandRepository = userCommandRepository;
            this.uSerQueryRepository = uSerQueryRepository;
        }
        public async Task<bool> Handle(DeletUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user =await uSerQueryRepository.GetUserById(request.Id);
                var resDelet =await userCommandRepository.Delete(user);
                return resDelet;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
