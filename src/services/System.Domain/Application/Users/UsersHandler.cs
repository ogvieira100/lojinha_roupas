using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.Users.CreateUsers;
using System.Domain.Application.Users.DeleteUsers;
using System.Domain.Application.Users.UpdateUsers;
using System.Domain.Data;
using System.Domain.Models;
using Util.Utils;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace System.Domain.Application.Users
{
    public class UsersHandler :
        IRequestHandler<CreateUsersCommand, CreateUsersResult>,
        IRequestHandler<UpdateUsersCommand, UpdateUsersResult>,
        IRequestHandler<DeleteUsersCommand, DeleteUsersResult>

    {
        readonly UserManager<ApplicationUser> _userManager;
        readonly IQueryUsers _queryUsers;
        readonly SystemDbContext _systemDbContext;

        public UsersHandler(IQueryUsers queryUsers,
            SystemDbContext systemDbContext,
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _queryUsers = queryUsers;
            _systemDbContext = systemDbContext; 
        }
        public async Task<CreateUsersResult> Handle(CreateUsersCommand request, CancellationToken cancellationToken)
        {
            var query = _queryUsers.GetAllUsers();
            var userFind = await query.Where(u => u.UserName == request.UserName
                             || u.Email == request.Email).AsNoTracking().FirstOrDefaultAsync();

            if (userFind != null)
            {
                throw new Exception("User with the same username or email already exists.");
            }
            var result = new CreateUsersResult();
            var user = new ApplicationUser
            {
                UserName = request.UserName,
                Email = request.Email,
                EmailConfirmed = true,
                BirthDate = CommonMethods.GetDateTimeToBrasilia(request.BirthDate),
                Active = true,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1,
                Name = request.Name
            };
            var resultAddUser = await _userManager.CreateAsync(user, request.Password);
            if (resultAddUser.Succeeded)
            {
                result.Id = user.Id;
                return result;
            }
            else
            {
                throw new Exception("Error creating user: " + string.Join(", ", resultAddUser.Errors.Select(e => e.Description)));
            }
        }

        public async Task<UpdateUsersResult> Handle(UpdateUsersCommand request, CancellationToken cancellationToken)
        {
            var query = _queryUsers.GetAllUsers();
            var userFind = await query.Where(u => u.UserName == request.UserName
                             || u.Email == request.Email && u.Id != request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (userFind != null)
            {
                throw new Exception("User with the same username or email already exists.");
            }

            userFind = await query.Where(u => u.Id != request.Id)
                 .AsNoTracking()
                 .FirstOrDefaultAsync();

            if (userFind == null)
            {
                throw new Exception("Usuário não encontrado.");
            }

            userFind.UserName = request.UserName;
            userFind.Email = request.Email;
            userFind.BirthDate = CommonMethods.GetDateTimeToBrasilia(request.BirthDate);
            userFind.Name = request.Name;
            userFind.DateUpdated = CommonMethods.GetDateTimeNow();
            userFind.IdUserUpdated = 1; // This should be the ID of the user making the update, hardcoded for example purposes.


            await _systemDbContext.SaveChangesAsync(cancellationToken);
            var result = new UpdateUsersResult();


            return result;
        }

        public async Task<DeleteUsersResult> Handle(DeleteUsersCommand request, CancellationToken cancellationToken)
        {
            var userResult = new DeleteUsersResult();
            var query = _queryUsers.GetAllUsers();
            var userFind = await query.Where(u => u.Id != request.Id)
                 .AsNoTracking()
                 .FirstOrDefaultAsync();

            if (userFind == null)
            {
                throw new Exception("Usuário não encontrado.");
            }
            userFind.Active = false;    
            userFind.DateUpdated = CommonMethods.GetDateTimeNow();  
            userFind.IdUserUpdated = 1; // This should be the ID of the user making the update, hardcoded for example purposes. 
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return userResult;
        }
    }
}
