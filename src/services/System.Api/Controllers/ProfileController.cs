using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.Profile.CreateProfiles;
using System.Domain.Application.Profile.DeleteProfiles;
using System.Domain.Application.Profile.UpdateProfiles;
using Util.Auth;
using Util.Web;

namespace System.Api.Controllers
{
    [Authorize]
    public class ProfileController : BaseController
    {
        private readonly IMediator _mediator;

        public ProfileController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        [HttpPost("novo-perfil")]
        [ClaimsAuthorize("Admin", "1")]
        public async Task<IActionResult> CreateProfile([FromBody] CreateProfileCommand createProfileCommand)
        {
                      
            var result = await _mediator.Send(createProfileCommand);
            return Ok(result);
        }

        [HttpPost("alterar-perfil")]
        [ClaimsAuthorize("Admin", "1")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfilesCommand  updateProfilesCommand)
        {

            var result = await _mediator.Send(updateProfilesCommand);
            return Ok(result);
        }

        [HttpPost("deletar-perfil")]
        [ClaimsAuthorize("Admin", "1")]
        public async Task<IActionResult> DeleteProfile([FromBody] DeleteProfilesCommand updateProfilesCommand)
        {

            var result = await _mediator.Send(updateProfilesCommand);
            return Ok(result);
        }

    }
}
