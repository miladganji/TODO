using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TODO.API.Controllers.Base;
using TOTO.Application.Command.User;
using TOTO.Application.Dto;
using TOTO.Application.Dto.User;
using TOTO.Application.Query.Auth;
using TOTO.Application.Query.User;
using TOTO.Domain.Entities;

namespace TODO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : IBaseController
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost()]
        [AllowAnonymous]
        public async Task<IActionResult> Insert(CreateUserCommand userCommand)
        {
            if (ModelState.IsValid)
            {
                var res = await _mediator.Send(userCommand);

                return Ok(ApiResult<User>.Success("عملیات با موفقیت انجام شد"));
            }
            else
            {
                return BadRequest(ApiResult<AuthQuery>.Fail("اطلاعات را به درستی وارد نمایید"));
            }

        }


        [HttpDelete]
        public async Task<IActionResult> Delete(DeletUserCommand deletUserCommand)
        {
            if (ModelState.IsValid)
            {
                var res = await _mediator.Send(deletUserCommand);

                return Ok(ApiResult<User>.Success("عملیات با موفقیت انجام شد"));
            }
            else
            {
                return BadRequest(ApiResult<AuthQuery>.Fail("اطلاعات را به درستی وارد نمایید"));
            }

        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateUserCommand updateUserCommand)
        {
            if (ModelState.IsValid)
            {
                var res = await _mediator.Send(updateUserCommand);

                return Ok(ApiResult<User>.Success("عملیات با موفقیت انجام شد"));
            }
            else
            {
                return BadRequest(ApiResult<AuthQuery>.Fail("اطلاعات را به درستی وارد نمایید"));
            }

        }


        [HttpGet]
       

        public async Task<IActionResult> GetAll()
        {
            
                var res = await _mediator.Send(new GetAllUserQuery());

                return Ok(ApiResult<List<GetAllUserDto>>.Success(res,"عملیات با موفقیت انجام شد"));
            

        }

        [HttpGet()]
        [Route("api/[controller]/GetAllById")]
        public async Task<IActionResult> GetUserById([FromQuery] int id)
        {
            
                var res = await _mediator.Send(new GetUserByIdQuery() {Id=id });

                return Ok(ApiResult<GetUserByIdDto>.Success(res, "عملیات با موفقیت انجام شد"));
           

        }
    }
}
