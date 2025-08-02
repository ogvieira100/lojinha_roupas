using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.Profile.CreateProfiles;
using System.Domain.Application.Profile.DeleteProfiles;
using System.Domain.Application.Profile.UpdateProfiles;
using System.Domain.Application.UsersxProfile.CreateUsersxProfile;
using System.Domain.Application.UsersxProfile.UpdateUsersxProfile;
using Util.Auth;
using Util.Web;

namespace System.Api.Controllers
{
    [Authorize]
    public class ProfilexUsersController : BaseController
    {
        private readonly IMediator _mediator;

        public ProfilexUsersController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));  
        }

        [HttpPost("vincular-usuario-perfils")]
        [ClaimsAuthorize("Admin", "1")]
        public async Task<IActionResult> CreateProfile([FromBody] CreatexProfilexUserCommand createProfileCommand)
        {

            var result = await _mediator.Send(createProfileCommand);
            return Ok(result);
        }

        [HttpPost("atualizar-usuario-perfils")]
        [ClaimsAuthorize("Admin", "1")]
        public async Task<IActionResult> UpdateProfilexUser([FromBody] UpdateProfilexUserCommand updateProfilexUserCommand)
        {
            var result = await _mediator.Send(updateProfilexUserCommand);
            return Ok(result);
        }
    }
}
