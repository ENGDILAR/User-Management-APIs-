

using FluentValidation;
using FluentValidation.AspNetCore;
using ApostropheTask.Data;
using ApostropheTask.Helpers;
using ApostropheTask.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ApostropheTask.Validators.Admin_Validation;
using ApostropheTask.DTOs.Request.Admin;
using ApostropheTask.DTOs.Request.Person;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers()
    .AddFluentValidation(v=>
    {
        v.RegisterValidatorsFromAssemblyContaining<AdminRequestDTO>();
        v.ImplicitlyValidateChildProperties = true;
    });


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<JWTOptions>(builder.Configuration.GetSection("Jwt"));

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("CS")));

builder.Services.AddScoped<TokenService>();

var JwtOptions = builder.Configuration.GetSection("Jwt").Get<JWTOptions>()!;
var Key = Encoding.UTF8.GetBytes(JwtOptions.SigningKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = JwtOptions.Issuer,
        ValidateAudience = true,
        ValidAudience = JwtOptions.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Key),
        ClockSkew = TimeSpan.Zero
    };
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
