using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using System.Domain.Application.Profile.CreateProfiles;
using System.Domain.Application.Profile.DeleteProfiles;
using System.Domain.Application.Profile.UpdateProfiles;
using System.Domain.Data;
using System.Domain.Models;
using Util.Data;
using Util.Utils;

namespace System.Domain.Application.Profile
{
    public class ProfileHandler :
        IRequestHandler<CreateProfileCommand, CreateProfileResult>,
        IRequestHandler<UpdateProfilesCommand, UpdateProfilesResult>,
        IRequestHandler<DeleteProfilesCommand, DeleteProfilesResult>
    {

        IBaseRepository<System.Domain.Models.Profile> _repository;
        IBaseRepository<System.Domain.Models.Functionality> _repositoryFunctionality;
        IBaseRepository<System.Domain.Models.FunctionalityxProfiles> _repositoryFunctionalityxProfiles;
        readonly SystemDbContext _systemDbContext;
        readonly DbSet<ApplicationUser> _DbSet;
        public ProfileHandler(SystemDbContext systemDbContext,IBaseRepository<System.Domain.Models.Functionality> repositoryFunctionality,
            IBaseRepository<System.Domain.Models.Profile> repository,
            IBaseRepository<Models.FunctionalityxProfiles> repositoryFunctionalityxProfiles)
        {
            _systemDbContext = systemDbContext;
            _repository = repository;
            _DbSet = _systemDbContext.Set<ApplicationUser>();
            _repositoryFunctionality = repositoryFunctionality;
            _repositoryFunctionalityxProfiles = repositoryFunctionalityxProfiles;
        }
        public async Task<CreateProfileResult> Handle(CreateProfileCommand request, CancellationToken cancellationToken)
        {
            if (request.Type == Models.ProfileType.Admin)
            {
                throw new Exception("Perfil admin não pode ser incluido.");
            }
           
            var profileResult = new CreateProfileResult();
            var profileAdd = new System.Domain.Models.Profile
            {
                Name = request.Name,
                Description = request.Description,
                Type = request.Type,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1, //TODO: Pegar o id do usuário logado 
                Active = true
            };

            var funcionalityTypesRequest = request.FunctionalityTypes.ToList();
            var listFunctionalityTypes = new List<System.Domain.Models.Functionality>();

            await TreatyFuncionality(
                funcionalityTypesRequest, 
                listFunctionalityTypes, cancellationToken);

            foreach (var functionality in request.FunctionalityTypes)
            {
                var funcionalityFound = listFunctionalityTypes.FirstOrDefault(f => f.FunctionalityType == functionality);
                var functionalityxProfilesAdd = new System.Domain.Models.FunctionalityxProfiles
                {
                    Functionality = funcionalityFound,
                    DateCreated = CommonMethods.GetDateTimeNow(),
                    IdUserInserted = 1, //TODO: Pegar o id do usuário logado 
                    Active = true
                };
                _repositoryFunctionalityxProfiles.Add(functionalityxProfilesAdd);
                profileAdd.FunctionalityxProfiles.Add(functionalityxProfilesAdd);
            }
            _repository.Add(profileAdd);
            await _repository.UnitOfWork.CommitAsync();
            profileResult.Id = profileAdd.Id;
            return profileResult;
        }

        /*tratar funcionalidades existentes e não existentes e incluir*/
        async Task TreatyFuncionality( 
            List<Models.FunctionalityType> funcionalityTypesRequest, 
            List<Models.Functionality> listFunctionalityTypes,
            CancellationToken cancellationToken =  default
            )
        {
            var funcionalitiesExists = await _repositoryFunctionality
                .RepositoryConsult
                .SearchAsync(f => funcionalityTypesRequest.Contains(f.FunctionalityType), cancellationToken);
            var funcionalitiesNotExists = 
                 funcionalityTypesRequest
                .Where(ft => !funcionalitiesExists.Any(f => f.FunctionalityType == ft))
                .ToList();

            foreach (var functionalityType in funcionalitiesNotExists)
            {
                var functionality = new System.Domain.Models.Functionality
                {
                    FunctionalityType = functionalityType,
                    Description = "Descrição da funcionalidade " + functionalityType.ToString(),
                    Name = "Nome da funcionalidade " + functionalityType.ToString(),
                    DateCreated = CommonMethods.GetDateTimeNow(),
                    IdUserInserted = 1, //TODO: Pegar o id do usuário logado ,
                    Active = true
                };
                listFunctionalityTypes.Add(functionality);
                _repositoryFunctionality.Add(functionality);
            }
            listFunctionalityTypes.AddRange(funcionalitiesExists);
        }

        public async Task<DeleteProfilesResult> Handle(DeleteProfilesCommand request, CancellationToken cancellationToken)
        {
            var resp = new DeleteProfilesResult();  
            var profile = await _repository.RepositoryConsult.GetByIdAsync(request.Id);
            if (profile == null)
            {
                throw new Exception("Perfil não encontrado");
            }
            if (profile.Type == Models.ProfileType.Admin)
            {
                throw new Exception("Perfil admin não pode ser deletado.");
            }
            profile.IdUserDeleted = 1; //TODO: Pegar o id do usuário logado
            profile.DateDeleted = CommonMethods.GetDateTimeNow();   
            profile.Active = false; // Desativar o perfil em vez de deletar 
            await _repository.UnitOfWork.CommitAsync();
            return resp;
        }

        public async Task<UpdateProfilesResult> Handle(UpdateProfilesCommand request, CancellationToken cancellationToken)
        {

            if (request.Type == Models.ProfileType.Admin)
            {
                throw new Exception("Perfil admin não pode ser atualizado.");
            }
            var resp = new UpdateProfilesResult();  
            var profile = await _repository.RepositoryConsult.GetByIdAsync(request.Id, cancellationToken);
            if (profile == null)
            { 
                throw new Exception("Perfil não encontrado");
            }

            profile.Name = request.Name;    
            profile.Description = request.Description;  
            profile.Type = request.Type;

            var funcionalityTypesRequest = request.FunctionalityTypes.ToList();
            var funcionalitiesxProfiles    = profile.FunctionalityxProfiles;
            var funcionalityTypes = funcionalitiesxProfiles.Select(x => x.Functionality.FunctionalityType);
            var funcionalityTypesActive = funcionalitiesxProfiles.Where(x => x.Functionality.Active).Select(x => x.Functionality.FunctionalityType);
            var funcionalityTypesNotActive = funcionalitiesxProfiles.Where(x=>!x.Functionality.Active).Select(x => x.Functionality.FunctionalityType);
            /*lista para desabilitar e adicionar*/
            var difDelete         = funcionalityTypesActive.Except(request.FunctionalityTypes).ToList();
            var difAdd            = request.FunctionalityTypes.Except(funcionalityTypes).ToList();
            var difUpdate         = request.FunctionalityTypes.Intersect(funcionalityTypesNotActive).ToList();   

            /*deletar funcionalidades*/
            var funcionalityxProfilesDelete =  funcionalitiesxProfiles
                .Where(x => difDelete.Contains(x.Functionality.FunctionalityType)).ToList();

            foreach (var funcionalityxProfile in funcionalityxProfilesDelete)
            {
                funcionalityxProfile.DateUpdated = CommonMethods.GetDateTimeNow();
                funcionalityxProfile.IdUserUpdated = 1; //TODO: Pegar o id do usuário logado
                funcionalityxProfile.Active = false;    
            }

            var listFunctionalityTypes = new List<System.Domain.Models.Functionality>();
            await TreatyFuncionality(
                funcionalityTypesRequest,
                listFunctionalityTypes);

            foreach (var functionality in difAdd)
            {
                var funcionalityFound = listFunctionalityTypes.FirstOrDefault(f => f.FunctionalityType == functionality);
                var functionalityxProfilesAdd = new System.Domain.Models.FunctionalityxProfiles
                {
                    Functionality = funcionalityFound,
                    DateCreated = CommonMethods.GetDateTimeNow(),
                    IdUserInserted = 1, //TODO: Pegar o id do usuário logado 
                    Active = true
                };
                _repositoryFunctionalityxProfiles.Add(functionalityxProfilesAdd);
                profile.FunctionalityxProfiles.Add(functionalityxProfilesAdd);
            }

            /*atualizar existentes se inativos*/
            profile.FunctionalityxProfiles.Where(x => difUpdate.Contains(x.Functionality.FunctionalityType))
                .ToList()
                .ForEach(x =>
                {
                    x.DateUpdated = CommonMethods.GetDateTimeNow();
                    x.IdUserUpdated = 1; //TODO: Pegar o id do usuário logado
                    x.Active = true;
                });
            _repository.Add(profile);
            await _repository.UnitOfWork.CommitAsync();
            return resp;    
        }
    }
}
