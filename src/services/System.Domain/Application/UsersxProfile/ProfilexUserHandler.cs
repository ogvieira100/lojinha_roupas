using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Domain.Application.UsersxProfile.CreateUsersxProfile;
using System.Domain.Application.UsersxProfile.DeleteUsersxProfile;
using System.Domain.Application.UsersxProfile.UpdateUsersxProfile;
using System.Domain.Data;
using System.Domain.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Util.Data;

namespace System.Domain.Application.UsersxProfile
{
    public class ProfilexUserHandler :
        IRequestHandler<CreatexProfilexUserCommand, CreateProfilexUserResult>,
        IRequestHandler<UpdateProfilexUserCommand, UpdateProfilexUserResult>,
        IRequestHandler<DeleteProfilexUserCommand, DeleteProfilexUserResult>

    {
        readonly SystemDbContext _systemDbContext;
        readonly DbSet<ApplicationUser> _DbSet;
        IBaseRepository<ProfilexUsers> _repository;
        IBaseRepository<System.Domain.Models.Profile> _repositoryProfile;
        public ProfilexUserHandler(IBaseRepository<ProfilexUsers> repository,
                                   SystemDbContext systemDbContext,
                                   IBaseRepository<System.Domain.Models.Profile> repositoryProfile)
        {

            _systemDbContext = systemDbContext ?? throw new ArgumentNullException(nameof(systemDbContext));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _repositoryProfile = repositoryProfile ?? throw new ArgumentNullException(nameof(repositoryProfile));
            _DbSet = _systemDbContext.Set<ApplicationUser>();
        }
        public async Task<CreateProfilexUserResult> Handle(CreatexProfilexUserCommand request, CancellationToken cancellationToken)
        {

            var userxProfile = await _DbSet.AsQueryable()
                .Where(x => x.Id == request.UserId).FirstOrDefaultAsync();

            if (userxProfile == null)
            {
                throw new Exception("Usuário não encontrado.");
            }
            var profiles =  await _repositoryProfile.RepositoryConsult.SearchAsync(x => request.ProfilesId.Contains(x.Id));
            if (profiles == null || (profiles != null && profiles.Count() != request.ProfilesId.Count()) )
            {
                throw new Exception("Perfils não encontrado.");  
            }
            

            var res = new CreateProfilexUserResult();
            foreach (var profileId in request.ProfilesId)
            {
                var exists = await _repository.RepositoryConsult.ExistsAsync(x => x.ProfileId == profileId && x.UserId == request.UserId);
                if (exists)
                    continue; // Se já existe, não adiciona novamente
                   
                var profilexUser = new ProfilexUsers
                {
                    UserId = request.UserId,
                    ProfileId = profileId,
                    DateCreated = Util.Utils.CommonMethods.GetDateTimeNow(),
                    IdUserInserted = 1, //TODO: Pegar o id do usuário logado,
                    Active = true
                };
                await _repository.AddAsync(profilexUser, cancellationToken);
            }

            await _repository.UnitOfWork.CommitAsync();    
            res.Id = userxProfile.Id;   
            return res;
        }

        public async Task<UpdateProfilexUserResult> Handle(UpdateProfilexUserCommand request, CancellationToken cancellationToken)
        {
             var res = new UpdateProfilexUserResult();  
             var profilexUser =  (await _repository.RepositoryConsult.SearchAsync(x => request.ProfilesId.Contains(x.ProfileId) && x.UserId == request.UserId ));
            
             var diffAdd = request.ProfilesId.Except(profilexUser.Select(x => x.ProfileId)).ToList();   
             var diffRemove = profilexUser.Where(x=>x.Active).Select(x => x.ProfileId).Except(request.ProfilesId).ToList();    
             var diffActive = request.ProfilesId.Intersect(profilexUser.Where(x => !x.Active).Select(x => x.ProfileId)).ToList();

            /*adicionar profiles*/
            foreach (var profileId in diffAdd)
            {
                var profilexUserAdd = new ProfilexUsers
                {
                    UserId = request.UserId,
                    ProfileId = profileId,
                    DateCreated = Util.Utils.CommonMethods.GetDateTimeNow(),
                    IdUserInserted = 1, //TODO: Pegar o id do usuário logado
                    Active = true
                };
               await _repository.AddAsync(profilexUserAdd, cancellationToken);    
            }

            /*remover profiles*/    
            var profilexUserRemove = profilexUser.Where(x => diffRemove.Contains(x.ProfileId)).ToList();
            foreach (var profilexUserItem in profilexUserRemove)
            {
                profilexUserItem.DateDeleted = Util.Utils.CommonMethods.GetDateTimeNow();
                profilexUserItem.IdUserUpdated = 1; //TODO: Pegar o id do usuário logado
                profilexUserItem.Active = false; // Desativar o perfil em vez de deletar 
                
            }

            /*ativar profiles*/
            var profilexUserActive = profilexUser.Where(x => diffActive.Contains(x.ProfileId)).ToList();
            foreach (var profilexUserItem in profilexUserActive)
            {
                profilexUserItem.DateUpdated = Util.Utils.CommonMethods.GetDateTimeNow();
                profilexUserItem.IdUserUpdated = 1; //TODO: Pegar o id do usuário logado
                profilexUserItem.Active = true; // Ativar o perfil
            }

            await _repository.UnitOfWork.CommitAsync();
            return res; 
        }

        public async Task<DeleteProfilexUserResult> Handle(DeleteProfilexUserCommand request, CancellationToken cancellationToken)
        {
            var deleteProfilexUserResult = new DeleteProfilexUserResult();
            var profilexUser = (await _repository.RepositoryConsult.SearchAsync(x => x.Id == request.Id))?.FirstOrDefault();
            if (profilexUser == null) { 
                throw new Exception("Perfil de usuário não encontrado.");   
            }
            profilexUser.IdUserDeleted = 1; //TODO: Pegar o id do usuário logado
            profilexUser.DateDeleted = Util.Utils.CommonMethods.GetDateTimeNow();   
            profilexUser.Active = false;
            await _repository.UnitOfWork.CommitAsync();   
            return deleteProfilexUserResult;
        }
    }
}
