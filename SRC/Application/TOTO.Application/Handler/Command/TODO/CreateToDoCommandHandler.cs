using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Command.TODO;
using TOTO.Domain.IRepository.Command;

namespace TOTO.Application.Handler.Command.TODO
{
    public class CreateToDoCommandHandler : IRequestHandler<CreateToDoCommand, bool>
    {
        private readonly IToDoCommandRepository toDoCommandRepository;

        public CreateToDoCommandHandler(IToDoCommandRepository toDoCommandRepository)
        {
            this.toDoCommandRepository = toDoCommandRepository;
        }
        public async Task<bool> Handle(CreateToDoCommand request, CancellationToken cancellationToken)
        {
            var res = await toDoCommandRepository.Insert(new Domain.Entities.ToDo()
            {
               Description=request.Description,
               Status=request.Status,
               Title=request.Title,
               

            });
            return res;
        }
    }
}
