### Objetivo 
 Passar todas as informações para automatizar a criação e desenvolvimento das aplicações esse projeto tem como finalidade criar soluções multiplataforma tanto mobile como desktop como web para atender os clientes esse é a estrutura do projeto.
 

### Api Controllers 

Baseado na estrutura dos controllers e diretório informados temos o modelo de controllers
esse é um exemplo de controller:.
```csharp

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


```



### Onde na estrutura temos os arquivos para criar os endpoints: 
    - CreateUsersCommand.cs que se refere ao command da api
    - CreateUsersResult.cs que é o retorno 
    - CreateUsersValidation.cs que é a validação da entrada de dados que pode ter       alguma    consulta a base de dados segue o exemplo dos arquivos


### CreateUsersCommand.cs:.  

```csharp

using MediatR;

namespace System.Domain.Application.Users.CreateUsers
{
    public class CreateUsersCommand : IRequest<CreateUsersResult>
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public DateTime BirthDate { get; set; }
        public string Name { get; set; }
    }
}


```

### CreateUsersResult.cs:.  

```csharp

namespace System.Domain.Application.Users.CreateUsers
{
    public class CreateUsersResult
    {
        public long Id { get; set; }
    }
}


```

### CreateUsersValidation.cs:.  

```csharp

using FluentValidation;

namespace System.Domain.Application.Users.CreateUsers
{
    public class CreateUsersValidation : AbstractValidator<CreateUsersCommand>
    {
        public CreateUsersValidation()
        {
            RuleFor(pr => pr.Email)
              .NotEmpty()
              .EmailAddress()
              .WithMessage("Atenção o e-mail deve ser um e-mail válido");

            RuleFor(pr => pr.UserName)
                .NotEmpty()
                .Length(3, 256)
                .WithMessage("Atenção UserName tem estar entre 3 e 256");

            RuleFor(pr => pr.Name)
               .NotEmpty()
               .Length(3, 100)
               .WithMessage("Atenção Nome tem estar entre 3 e 100");

            RuleFor(pr => pr.Password)
                .NotEmpty()
                .Length(6, 20)
                .WithMessage("Atenção a senha deve ter entre 6 e 20 caracteres");

            RuleFor(pr => pr.ConfirmPassword)
                .NotEmpty()
                .Equal(pr => pr.Password)
                .WithMessage("Atenção a senha e a confirmação de senha não são iguais");

            RuleFor(pr => pr.BirthDate)
                .NotEmpty()
                .Must(pr => pr < DateTime.Now.AddYears(-18))
                .WithMessage("Atenção a data de nascimento deve ser maior que 18 anos");
        }

    }
}



```

### Note que depois de utilizarmos a validation colocamos a mesma para validar no startup

```csharp

builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomersValidation>();

```

### Depois de criar as operações de persistencia temos a camada de query onde temos as instruções de consulta da entidade como no exemplo:. 

```csharp 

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


```
### Temos o mapeamento do banco de dados para poder persistir e consultar sempre herdando de base mapping

```csharp

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models;
using Util.Data;

namespace System.Domain.Mapping
{
    public class ProfileMapping : BaseMapping<Profile>
    {
        public override void Configure(EntityTypeBuilder<Profile> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("Name");

            builder.Property(x => x.Description)
                .IsRequired()
                .HasColumnName("Description");

            builder.Property(x => x.Type)
                .IsRequired()
                .HasColumnName("Type")
                .HasMaxLength(200)   
                .HasConversion<string>(); 

            builder.ToTable("Profile"); 
        }

        public override TypeDatabase GetTypeDatabase()
        => TypeDatabase.Postgres; // Defina o tipo de banco de dados aqui, se necessário
    }
}

```
### Sempre uso um handler para manipular meu objeto em todas as operações insert, update, delete como segue o código abaixo:. 

```csharp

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


```

### Esse é um exemplo de uma entidade todas herdam de BaseEntity



```csharp

 public class Profile: BaseEntity
    {
        public string Name { get; set; } = string.Empty;    

        public string Description { get; set; } = string.Empty; 

        public ProfileType Type { get; set; } = ProfileType.User;

        public virtual List<FunctionalityxProfiles> FunctionalityxProfiles { get; set; }
        public virtual List<ProfilexUsers> ProfilexUsers { get; set; } = new List<ProfilexUsers>();  
        public Profile()
        {
            FunctionalityxProfiles = new List<FunctionalityxProfiles>();    
        }
    }

```

### Por conta do entity framework com lazy loading sempre temos a palavra reservada virtual nas classes dentro das nossas entidades como mostrado abaixo

```csharp

 public virtual List<FunctionalityxProfiles> FunctionalityxProfiles { get; set; }

```

### Todas as entidades herdam de BaseEntity 

```csharp

   public abstract class BaseEntity 
   {
       public long Id { get; set; }
       public DateTime? DateUpdated { get; set; }
       public long? IdUserUpdated { get; set; }
       public DateTime? DateDeleted { get; set; }
       public long? IdUserDeleted { get; set; }
       public DateTime DateCreated { get; set; }
       public long IdUserInserted { get; set; }
       public bool Active { get; set; }

       protected BaseEntity()
       {
           DateCreated = CommonMethods.GetDateTimeNow();
           Active = true;
       }

   }

```



### Sempre que for criar a estrutura do objeto crie todas as operações insert, update, delete utilizando as notações mais importantes da api rest put, post, delete 

### Com essa estrutura consigo criar uma entidade na minha api Rest 

