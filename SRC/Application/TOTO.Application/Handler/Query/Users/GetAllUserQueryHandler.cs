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
    public class GetAllUserQueryHandler : IRequestHandler<GetAllUserQuery, List<GetAllUserDto>>
    {
        private readonly IUSerQueryRepository uSerQueryRepository;
        private readonly IMapper mapper;

        public List<GetAllUserDto> AllRecord { get; set; }

        public GetAllUserQueryHandler(IUSerQueryRepository uSerQueryRepository,IMapper Mapper)
        {
            this.uSerQueryRepository = uSerQueryRepository;
            mapper = Mapper;
            AllRecord = new List<GetAllUserDto>();
        }
        public async Task<List<GetAllUserDto>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var List =await uSerQueryRepository.GetAll();
                foreach (var item in List)
                {
                    AllRecord.Add(mapper.Map<GetAllUserDto>(item));
                }
                return AllRecord;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
