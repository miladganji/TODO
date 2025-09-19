using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOTO.Application.Command.TODO
{
    public class DeletToDoCommand:IRequest<bool>
    {
        public int Id { get; set; }
    }
}
