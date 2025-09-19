using MediatR;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Command.TODO;
using TOTO.Domain.IRepository.Command;

namespace TOTO.Application.Handler.Command.TODO
{
    public class DeleteToDoCommandHandler : IRequestHandler<DeletToDoCommand, bool>
    {
        private readonly IToDoCommandRepository toDoCommandRepository;

        public DeleteToDoCommandHandler(IToDoCommandRepository toDoCommandRepository)
        {
            this.toDoCommandRepository = toDoCommandRepository;
        }
        public async Task<bool> Handle(DeletToDoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var TodoRecord =await toDoCommandRepository.GetToDoById(request.Id);
                var resDelet =await toDoCommandRepository.Delete(TodoRecord);
                return true;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
