using System.Domain.Application.Profile.Dto;
using System.Domain.Models;
using Util.Data;

namespace System.Domain.Application.Profile
{
   
    public interface IQueryProfile
    {
        Task<System.Domain.Models.Profile?> GetProfileByIdAsync(long id, CancellationToken cls = default);
       
        Task<ProfileDto> GetProfileFuncionalityByIdAsync(long id, CancellationToken cls = default);
    }

    public class QueryProfile : IQueryProfile
    {
        // This class can be extended with properties or methods in the future
        IBaseRepository<Models.Profile> _repositoryProfile;
        public QueryProfile(IBaseRepository<Models.Profile> repositoryProfile)
        {
            _repositoryProfile = repositoryProfile; 
        }
        public async Task<Models.Profile?> GetProfileByIdAsync(long id, CancellationToken cls = default)
        => await _repositoryProfile.RepositoryConsult.GetByIdAsync(id,cls);

        public async Task<ProfileDto> GetProfileFuncionalityByIdAsync(long id, CancellationToken cls = default)
        {
            var ret = new ProfileDto(); 
            var  profile  =  await _repositoryProfile.RepositoryConsult.GetByIdAsync(id, cls);
            if (profile == null)
            {
                throw new Exception("Perfil não encontrado");
            }   

            var functionalities = profile.FunctionalityxProfiles
                                 .Where(x=>x.Functionality.Active)
                                 .Select(x=>x.Functionality);
            foreach (var functionality in functionalities)
            {
                ret.Functionalityies.Add(new FunctionalityDto
                {
                    Id = (int)functionality.FunctionalityType,
                    Name = functionality.Name,
                });
            }
            return ret;
        }
    }
}
