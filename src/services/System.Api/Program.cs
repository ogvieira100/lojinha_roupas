using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Domain;
using System.Domain.Application.Customers.CreateCustomers;
using System.Domain.Application.Users;
using System.Domain.Application.Users.CreateUsers;
using System.Domain.Data;
using System.Domain.Models;
using System.Text;
using System_Cores.Auth;
using Util.Auth;
using Util.Data;
using Util.Exception;
using Util.Utils;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Minha API", Version = "v1" });

    // Adiciona o esquema de segurança JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token JWT como: Bearer {seu token}"
    });

    // Aplica o esquema a todas as operações
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});


/*add DB postgres*/
builder.Services.AddDbContext<SystemDbContext>(options =>
               options.UseNpgsql(
                   builder.Configuration.GetConnectionString("DefaultConnection")
               ).EnableSensitiveDataLogging()
                .UseLazyLoadingProxies()
           );

/*add jwt*/
AppJwtSettings jwtSettings = new();
builder.Configuration.GetSection("AppJwtSettings").Bind(jwtSettings);
var key = Encoding.ASCII.GetBytes(jwtSettings.SecretKey);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = true;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidIssuer = jwtSettings.Issuer
        };
    });
/*add identity*/
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.User.RequireUniqueEmail = true;

})
  .AddErrorDescriber<Util.Auth.IdentityMensagensPortugues>()
  .AddEntityFrameworkStores<SystemDbContext>()
  .AddDefaultTokenProviders();
/*add mediatr*/
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(Program).Assembly,
        typeof(ApplicationAssemblyReference).Assembly
    );
});
/*add base register*/
DependencyResolver.RegisterDependencies(builder);
/*add registers*/
builder.Services.AddScoped<IDbContext, SystemDbContext>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SystemDbContext>(); 
builder.Services.AddScoped<IQueryUsers, QueryUsers>();
builder.Services.AddScoped<AspNetUsr>();
builder.Services.AddScoped<JwtBuilder>();

builder.Services.Configure<AppJwtSettings>((c) => builder.Configuration.GetSection("AppJwtSettings").Bind(c));
builder.Services.AddScoped(scoped=> jwtSettings);
//builder.Services.AddScoped<IQueryEvents, QueryEvents>();

/*validations */
builder.Services.AddValidatorsFromAssemblyContaining<CreateUsersCommand>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomersValidation>();


builder.Services.AddCors(options =>
{

    options.AddPolicy("Development",
          builder =>
              builder
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowAnyOrigin()
              ); // allow credentials

    options.AddPolicy("Production",
        builder =>
            builder
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowAnyOrigin()
              ); // allow credentials
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<NotFoundExceptionHandler>();
//builder.Services.AddExceptionHandler<BussinessRequestExceptionHandler>();
builder.Services.AddProblemDetails();



var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
    app.UseCors("Development");
}
else
{
    //app.UseDeveloperExceptionPage();
 app.UseSwagger();
app.UseSwaggerUI();
    app.UseCors("Production");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseAuthentication();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    using (var appContext = scope.ServiceProvider.GetRequiredService<SystemDbContext>())
    {
        try
        {
            appContext.Database.Migrate();
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
app.Run();
