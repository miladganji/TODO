using Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using TODO.Infra.Data;
using TODO.Infra.Repository.Command.TODO;
using TODO.Infra.Repository.Command.User;
using TODO.Infra.Repository.Query.ToDO;
using TODO.Infra.Repository.Query.User;
using TOTO.Application.Command.User;
using TOTO.Application.Helpers;
using TOTO.Domain.IRepository.Command;
using TOTO.Domain.IRepository.Query;
using TOTO.Domain.IRepository.Query.Base;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
var connString = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($"Connection String: {connString}");
builder.Services.AddDbContext<ToDoDbContext>(config => {
    config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddAutoMapper(typeof(MapperProfile));
builder.Services.AddScoped<IUserCommandRepository, UserCommandRepository>();
builder.Services.AddScoped<IUSerQueryRepository, UserQueryRepository>();
builder.Services.AddScoped<IToDoCommandRepository, ToDoCommandRepository>();
builder.Services.AddScoped<IToDoQueryREpository, ToDoQueryRepository>();


builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "MyAPI", Version = "v1" });
    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });

    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});
builder.Services.AddMediatR(typeof(CreateUserCommand).GetTypeInfo().Assembly);
builder.Services.AddJwt(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
