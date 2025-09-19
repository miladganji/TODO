using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Command.User;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;

namespace TOTO.Application.Handler.Command.User
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, bool>
    {
        private readonly IUserCommandRepository userCommandRepository;

        public CreateUserCommandHandler(IUserCommandRepository userCommandRepository)
        {
            this.userCommandRepository = userCommandRepository;
        }

        public async  Task<bool> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var res = await userCommandRepository.Insert(new Domain.Entities.User()
            {
                Fullname = request.Name,
                NationalCode = request.NationalCode,
                Password = request.Password,
                UserName = request.UserName,


            });
            return res;
        }
    }
}
