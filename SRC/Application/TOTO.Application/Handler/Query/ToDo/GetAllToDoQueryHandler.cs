using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Query.ToDo;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Query.Base;

namespace TOTO.Application.Handler.Query.ToDo
{
    public class GetAllToDoQueryHandler : IRequestHandler<GetAllToDoQuery,List<Domain.Entities.ToDo>>
    {
        private readonly IToDoQueryREpository toDoQueryREpository;

        public GetAllToDoQueryHandler(IToDoQueryREpository toDoQueryREpository)
        {
            this.toDoQueryREpository = toDoQueryREpository;
        }

        public async Task<List<Domain.Entities.ToDo>> Handle(GetAllToDoQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var list = await toDoQueryREpository.GetAll();
                return list;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
