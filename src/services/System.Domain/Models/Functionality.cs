using System.ComponentModel;
using Util.Domain;

namespace System.Domain.Models
{
    public enum FunctionalityType
    {
        /*Users*/
        [Description("Listar Usuários")]
        ListUsers = 1,
        [Description("Atualizar Usuários")]
        UpdateUsers = 2,
        [Description("Deletar Usuários")]
        DeleteUsers = 3,
        [Description("Inserir Usuários")]
        InsertUsers = 4,
        /*Fim*/
        /*Profiles*/
        [Description("Listar Profiles")]
        ListProfiles = 5,
        [Description("Atualizar Profiles")]
        UpdateProfiles = 6,
        [Description("Deletar Profiles")]
        DeleteProfiles = 7,
        [Description("Insert Profiles")]
        InsertProfiles = 8,
        /*Fim*/
        /*ProfilexUsers*/
        [Description("Listar ProfilesxUsers")]
        ListProfilexUsers = 9,
        [Description("Vincular ProfilesxUsers")]
        LinkProfilexUsers = 10,
        [Description("Desvincular ProfilesxUsers")]
        UnlinkProfilexUsers = 11
        /*Fim*/
    }
    public class Functionality:BaseEntity
    {
        public FunctionalityType FunctionalityType { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public virtual IEnumerable<FunctionalityxProfiles> FunctionalityxProfiles { get; set; }

        public Functionality()
        {
            FunctionalityxProfiles = new List<FunctionalityxProfiles>();    
        }
    }
}
