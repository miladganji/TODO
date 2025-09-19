using AutoMapper;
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
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly IUserCommandRepository userCommandRepository;
        private readonly IMapper mapper;

        public UpdateUserCommandHandler(IUserCommandRepository userCommandRepository, IMapper Mapper)
        {
            this.userCommandRepository = userCommandRepository;
            mapper = Mapper;
        }
        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {

            try
            {
                var UpdateUSer = mapper.Map<Domain.Entities.User>(request);
                var resUpdate = await userCommandRepository.Update(UpdateUSer);
                return resUpdate;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
