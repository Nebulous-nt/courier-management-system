
using MediatR;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens; 
using UserService.Infrastructure;
using UserService.Application; 
using Microsoft.OpenApi.Models;
using FluentValidation;
using UserService.Application.Validators;


var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;
var Environment = builder.Environment;

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
    c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo { Title = "UserService API", Version = "v1", Description = "API for managing users" });

        // Optional: include XML comments if you want method summaries in Swagger 
        var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml"; 
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile); 
        if (File.Exists(xmlPath)) 
        {
             c.IncludeXmlComments(xmlPath); 
        }
    }       
);

builder.Services.AddInfrastructure(configuration);
builder.Services.AddApplication();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(UserService.Application.Handlers.CreateUserHandler).Assembly);

});
// Register AutoMapper profiles from your assemblies
builder.Services.AddAutoMapper(cfg =>
{
    // Optional: configure global mapping settings here
}, typeof(Program).Assembly, typeof(UserService.Application.Mapping.UserProfile).Assembly);

// builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();
// builder.Services.AddValidatorsFromAssemblyContaining<UserService.Application.Validators.CreateUserValidator>();
// builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = configuration["keycloak:Authority"];
        options.Audience = configuration["keycloak:Audience"];
        options.RequireHttpsMetadata = false; // dev only
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true
        };
    });
    
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c=>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "UserService API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}
// app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
