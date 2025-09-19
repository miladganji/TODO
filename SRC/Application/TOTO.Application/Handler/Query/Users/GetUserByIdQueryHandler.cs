using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Dto.User;
using TOTO.Application.Query.User;
using TOTO.Domain.IRepository.Query;

namespace TOTO.Application.Handler.Query.Users
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, GetUserByIdDto>
    {
        private readonly IUSerQueryRepository uSerQueryRepository;
        private readonly IMapper mapper;

        public GetUserByIdQueryHandler(IUSerQueryRepository uSerQueryRepository,IMapper mapper)
        {
            this.uSerQueryRepository = uSerQueryRepository;
            this.mapper = mapper;
        }

        public async Task<GetUserByIdDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await uSerQueryRepository.GetUserById(request.Id);
                var finalresult = mapper.Map<GetUserByIdDto>(user);
                return finalresult;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
