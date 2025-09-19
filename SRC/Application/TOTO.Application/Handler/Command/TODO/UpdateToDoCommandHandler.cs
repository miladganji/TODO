using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Command.TODO;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;

namespace TOTO.Application.Handler.Command.TODO
{
    public class UpdateToDoCommandHandler : IRequestHandler<UpdateToDoCommand, bool>
    {
        private readonly IToDoCommandRepository toDoCommandRepository;
        private readonly IMapper Mapper;


        public UpdateToDoCommandHandler(IToDoCommandRepository toDoCommandRepository,IMapper  Mapper)
        {
            this.toDoCommandRepository = toDoCommandRepository;
            this.Mapper = Mapper;

        }
        public async Task<bool> Handle(UpdateToDoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var UpdateToDo = Mapper.Map<ToDo>(request);
                var resUpdate =await toDoCommandRepository.Update(UpdateToDo);
                return resUpdate;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
