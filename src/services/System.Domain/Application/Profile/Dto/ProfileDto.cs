using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System.Domain.Application.Profile.Dto
{
    public class ProfileDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<FunctionalityDto> Functionalityies { get; set; }
        public ProfileDto()
        {
            Functionalityies = new List<FunctionalityDto>();    
        }
    }
}
