using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TODO.API.Controllers.Base;
using TOTO.Application.Command.TODO;
using TOTO.Application.Dto;
using TOTO.Application.Query.Auth;
using TOTO.Application.Query.ToDo;
using TOTO.Domain.Entities;

namespace TODO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class TODOController : IBaseController
    {

        private readonly IMediator _mediator;
        public TODOController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetToDo()
        {
            try
            {
                var list =await _mediator.Send(new GetAllToDoQuery());
                return Ok(ApiResult<List<ToDo>>.Success(list, "عملیات با موفقیت انجام شد"));

            }
            catch (Exception)
            {

                return BadRequest(ApiResult<AuthQuery>.Fail("خطای ناشناخته"));

            }
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody]UpdateToDoCommand updateToDoCommand)
        {
            if (ModelState.IsValid)
            {
                var res = await _mediator.Send(updateToDoCommand);

                return Ok(ApiResult<User>.Success("عملیات با موفقیت انجام شد"));
            }
            else
            {
                return BadRequest(ApiResult<AuthQuery>.Fail("اطلاعات را به درستی وارد نمایید"));
            }
        }
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody]CreateToDoCommand createToDoCommand)
        {
            if (ModelState.IsValid)
            {
                var res = await _mediator.Send(createToDoCommand);

                return Ok(ApiResult<User>.Success("عملیات با موفقیت انجام شد"));
            }
            else
            {
                return BadRequest(ApiResult<AuthQuery>.Fail("اطلاعات را به درستی وارد نمایید"));
            }
        }
        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody]DeletToDoCommand deletToDoCommand)
        {

            if (ModelState.IsValid)
            {
                var res = await _mediator.Send(deletToDoCommand);

                return Ok(ApiResult<User>.Success("عملیات با موفقیت انجام شد"));
            }
            else
            {
                return BadRequest(ApiResult<AuthQuery>.Fail("اطلاعات را به درستی وارد نمایید"));
            }
        }
    }
}
