using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Domain.Application.Users.Dto;
using System.Domain.Application.Users.Request;
using System.Domain.Data;
using System.Domain.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Util.Auth;
using Util.Data;
using static Dapper.SqlMapper;

namespace System.Domain.Application.Users
{
    public interface IQueryUsers
    {
        Task<ApplicationUser?> GetUserByIdAsync(long id);
        IQueryable<ApplicationUser> GetAllUsers();
        Task<UserLoginDto> GetUserLoginAsync(UserLoginRequest userLoginRequest);


    }
    public class QueryUsers : IQueryUsers
    {
        readonly SystemDbContext _systemDbContext;
        readonly DbSet<ApplicationUser> _DbSet;

        readonly SignInManager<ApplicationUser> _signInManager;
        readonly UserManager<ApplicationUser> _userManager;
        readonly JwtBuilder _jwtBuilder;



        public QueryUsers(JwtBuilder jwtBuilder, SystemDbContext systemDbContext, UserManager<ApplicationUser> userManager,  SignInManager<ApplicationUser> signInManager)
        {
            _jwtBuilder = jwtBuilder ?? throw new ArgumentNullException(nameof(jwtBuilder));    
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager)); 
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));   
            _systemDbContext = systemDbContext;
            _DbSet = _systemDbContext.Set<ApplicationUser>();
        }

        public IQueryable<ApplicationUser> GetAllUsers()
        => _DbSet.AsQueryable();

        public async Task<ApplicationUser?> GetUserByIdAsync(long id)
        => await _DbSet.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

        public async Task<UserLoginDto> GetUserLoginAsync(UserLoginRequest userLogin)
        {
            var result = await _signInManager.PasswordSignInAsync(userLogin.UserName, userLogin.Password, false, true);
            var query = _DbSet.AsQueryable();
            if (result.Succeeded)
            {
                var user = query.FirstOrDefault(u => u.UserName == userLogin.UserName || u.Email == userLogin.UserName);
                var profilexUsers = user.ProfilexUsers;
                var profiles = profilexUsers.Select(p => p.Profile).ToList();
                var functionalityxProfiles = profiles.SelectMany(p => p.FunctionalityxProfiles);
                var funcionalitys = functionalityxProfiles.Select(f => f.Functionality).ToList();

                var listRoles = new List<string>();
                var claims = (await GetClaimsUser(new List<Claim>(), user)).ToList();

                foreach (var functionality in funcionalitys)
                    listRoles.Add(functionality.FunctionalityType.ToString());
                
                /*é admin*/
                if (profiles.Any(x => x.Id == 1))
                    claims.Add(new Claim(ProfileType.Admin.ToString(), "1"));
                
                var token = await GenerateJwt(listRoles, claims, user.Id.ToString(), user.Email);
                return GetResponseToken(token, user, claims, Guid.NewGuid());
            }
            else if (result.IsLockedOut)
                throw new Exception("User is locked out. Please try again later.");
            else if (result.IsNotAllowed)
                throw new Exception("User is NotAllowed out. Please try again later.");
            else
                throw new Exception("Invalid login attempt. Please check your username and password.");
        }

        async Task<string> GenerateJwt(List<string> roles,
          List<Claim> addclaims,
          string userId,
          string email)
        {

            if (addclaims == null)
                addclaims = new List<Claim>();

            if (!string.IsNullOrEmpty(userId) && !addclaims.Any(x => x.Type == JwtRegisteredClaimNames.Sub))
                addclaims.Add(new Claim(JwtRegisteredClaimNames.Sub, userId));
            if (!string.IsNullOrEmpty(email) && !addclaims.Any(x => x.Type == JwtRegisteredClaimNames.Email))
                addclaims.Add(new Claim(JwtRegisteredClaimNames.Email, email));

            foreach (var role in roles)
                addclaims.Add(new Claim(ClaimTypes.Role, role));
            return _jwtBuilder.BuildToken(addclaims);
        }

        UserLoginDto GetResponseToken(string encodedToken,
            ApplicationUser user,
            IEnumerable<Claim> claims,
            Guid refreshToken)
        {
            return new UserLoginDto
            {
                RefreshToken = refreshToken,
                AccessToken = encodedToken,
                ExpiresIn = TimeSpan.FromHours(1).TotalSeconds,
                UserToken = new UserTokenDto
                {
                    Id = user.Id.ToString(),
                    Email = user.Email ?? "",
                    Name = user.NormalizedUserName ?? "",
                    Claims = claims.Select(c => new UserClaimDto { Type = c.Type, Value = c.Value })
                }
            };
        }
        static long ToUnixEpochDate(DateTime date)
           => (long)Math.Round((date.ToUniversalTime() - new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero)).TotalSeconds);

        async Task<IEnumerable<Claim>> GetClaimsUser(ICollection<Claim> claims, ApplicationUser user)
        {
            var userRoles = await _userManager.GetRolesAsync(user);

            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.NameId, user.Id.ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Nbf, ToUnixEpochDate(DateTime.UtcNow).ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Iat, ToUnixEpochDate(DateTime.UtcNow).ToString(), ClaimValueTypes.Integer64));
            foreach (var userRole in userRoles)
            {
                claims.Add(new Claim("role", userRole));
            }

            return claims;
        }
    }
}
