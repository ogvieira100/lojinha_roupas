using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Domain.Application.Users;
using System.Domain.Application.Users.CreateUsers;
using System.Domain.Application.Users.DeleteUsers;
using System.Domain.Application.Users.Dto;
using System.Domain.Application.Users.Request;
using System.Domain.Application.Users.UpdateUsers;
using System.Domain.Data;
using System.Domain.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Util.Auth;
using Util.Web;

namespace System.Api.Controllers
{
    [Authorize]
    public class UsersController : BaseController
    {

        private readonly IMediator _mediator;
        readonly SignInManager<ApplicationUser> _signInManager;
        readonly UserManager<ApplicationUser> _userManager;
        readonly JwtBuilder _jwtBuilder;
        readonly SystemDbContext _systemDbContext;
        DbSet<ApplicationUser> _usersDbSet;
        readonly IQueryUsers _queryUsers;

        public UsersController(IMediator mediator,
            UserManager<ApplicationUser> userManager,
            JwtBuilder jwtBuilder,
            IQueryUsers queryUsers,
            SystemDbContext systemDbContext,
            SignInManager<ApplicationUser> signInManager)
        {
            _queryUsers = queryUsers ?? throw new ArgumentNullException(nameof(queryUsers));    
            _systemDbContext = systemDbContext ?? throw new ArgumentNullException(nameof(systemDbContext));
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
            _mediator = mediator;
            _jwtBuilder = jwtBuilder ?? throw new ArgumentNullException(nameof(jwtBuilder));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _usersDbSet = _systemDbContext.Set<ApplicationUser>();
        }

        [HttpGet("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromQuery] UserLoginRequest userLogin)
        {
           return await _queryUsers.GetUserLoginAsync(userLogin) switch
            {
                UserLoginDto userLoginDto => Ok(userLoginDto),
                _ => Unauthorized("Invalid login attempt. Please check your username and password.")
            };  
        }



        [HttpDelete("deletar-conta")]
        [ClaimsAuthorize("Admin","1")]        
        public async Task<IActionResult> Delete([FromBody] DeleteUsersCommand userRegister)
        {
            var userCreatedResponse = await _mediator.Send(userRegister);
            return Ok(userCreatedResponse);
        }

        [HttpPost("nova-conta")]
        [ClaimsAuthorize("Admin", "1")]
        public async Task<IActionResult> Register([FromBody] CreateUsersCommand userRegister)
        {
            var userCreatedResponse = await _mediator.Send(userRegister);
            return Ok(userCreatedResponse);
        }

        [HttpPut("atualizar-conta")]
        [ClaimsAuthorize("Admin", "1")]
        public async Task<IActionResult> Update([FromBody] UpdateUsersCommand userRegister)
        {
            var userCreatedResponse = await _mediator.Send(userRegister);
            return Ok(userCreatedResponse);
        }
    }
}
