using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOTO.Application.Dto.User
{
    public class GetUserByIdDto
    {

        public required string Fullname { get; set; }

        public required string NationalCode { get; set; }

        public required string UserName { get; set; }
    }
}
