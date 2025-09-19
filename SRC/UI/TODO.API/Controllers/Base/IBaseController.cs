using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TODO.API.Controllers.Base
{
    [Route("api/[controller]")]
    [ApiController]
    public class IBaseController : ControllerBase
    {
    }
}
