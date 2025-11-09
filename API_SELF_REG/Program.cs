/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                             When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
MuthuPandi K, Santhosh S, Vignesh AB            10-Apr-2023              		    Initial 

BharatiSenthil Kumar.C                          26-Nov-2024                         Changed for Encrypted Appsettings.json 
MuthuPandi K                                    26-Nov-2024                         Changed for Encrypted Appsettings.json 
BharatiSenthil Kumar.C                          06-Dec-2024                         Changed for Encrypted Appsettings.json 
BharatiSenthil Kumar.C                          19-Dec-2024                         Modified code to resolve Veracode Warning
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using API_SELF_REG.JWT;
using BAL_SELF_REG.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using DAL_SELF_REG.AES_Services;
using API_SELF_REG.Services;
using Microsoft.AspNetCore.Mvc.Authorization;
using DAL_SELF_REG.OracleConnectionServices;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;
var env = configuration["Env"];
var key = Environment.GetEnvironmentVariable(env);
AESEncrypt boAES = new AESEncrypt(key + "|" + Convert.ToBase64String(new byte[16]), "Program.cs");
String decValue = string.Empty;

decValue = boAES.DecFromBase64(configuration["JWT:Key"]);
Environment.SetEnvironmentVariable("JWT:Key", decValue, EnvironmentVariableTarget.Process);

decValue = boAES.DecFromBase64(configuration["ConnectionStrings:SelfRegConn:ConnectionString"]);
Environment.SetEnvironmentVariable("SelfRegConn:ConnectionString", decValue, EnvironmentVariableTarget.Process);

decValue = boAES.DecFromBase64(configuration["ConnectionStrings:SelfRegConn:ProviderName"]);
Environment.SetEnvironmentVariable("SelfRegConn:ProviderName", decValue, EnvironmentVariableTarget.Process);

OracleDB.OracleConnection = boAES.DecFromBase64(builder.Configuration.GetConnectionString("MyConnStr"));
OracleConfiguration.OracleDataSources.Add(boAES.DecFromBase64(configuration["OracleDataSource:TNSName"]), boAES.DecFromBase64(configuration["OracleDataSource:TNSDescriptor"]));
OracleConfiguration.BindByName = false; //Used for stored procedure 

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<IEmployeeVerificationBAL, EmployeeVerificationBAL>();
builder.Services.AddSingleton<ICreatePasswordBAL, CreatePasswordBAL>();
builder.Services.AddSingleton<ISelfRegStepperBAL, SelfRegStepperBAL>();
builder.Services.AddSingleton<IEmployeeLoginBAL, EmployeeLoginBAL>();
builder.Services.AddSingleton<IDependentBAL, DependentBAL>();
builder.Services.AddSingleton<ITFASelfRegBAL, TFASelfRegBAL>();
builder.Services.AddSingleton<IDemographicsBAL, DemographicsBAL>();
builder.Services.AddSingleton<ISelfRegTelerikReportBAL, SelfRegTelerikreportBAL>();
builder.Services.AddSingleton<IAttachmentBAL, AttachmentBAL>();
builder.Services.AddSingleton<ICustomFormsBAL, CustomFormsBAL>();
builder.Services.AddSingleton<IUserSelectionBAL, UserSelectionBAL>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddTransient<IJWTRepository, JWTRepository>();
builder.Services.AddTransient<IPIIAPIKeyGenBAL, PIIAPIKeyGenBAL>();


builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    var Key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));
    o.SaveToken = true;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = configuration["JWT:Issuer"],
        ValidAudience = configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Key),
        ClockSkew = TimeSpan.Zero
    };

    o.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context => {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("IS-TOKEN-EXPIRED", "true");
            }
            return Task.CompletedTask;
        }
    };
});

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add(new AuthorizeFilter());
    options.Filters.Add(new ValidateModelAttribute());
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API_SELF_REG",
        Version = "v1"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 1safsfsdfdfd\"",
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});
builder.Services.AddCors();
var app = builder.Build();

// Configure the HTTP request pipeline.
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
