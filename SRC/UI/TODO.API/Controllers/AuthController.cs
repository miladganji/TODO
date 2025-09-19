using Auth;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TODO.API.Controllers.Base;
using TOTO.Application.Dto;
using TOTO.Application.Query.Auth;
using TOTO.Domain.Entities;

namespace TODO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : IBaseController
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] AuthQuery authQuery)
        {

            if (ModelState.IsValid)
            {
                var res = await _mediator.Send(authQuery);
                if (res is null)
                {
                    return NotFound(ApiResult<AuthQuery>.Fail("نام کاربری یا رمز عبور اشتباه است"));
                }
                else
                {
                    return Ok(ApiResult<JsonWebToken>.Success(res,"عملیات با موفقیت انجام شد"));
                }
            }
            else
            {
                return BadRequest(ApiResult<AuthQuery>.Fail("اطلاعات را به درستی وارد نمایید"));
            }
               

        }
    }
}
