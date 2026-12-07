using BackendDevModule2.Auth;
using BackendDevModule2.Endpoints;
using BackendDevModule2.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHttpLogging(_ => { });
builder.Services.AddApiAuth(builder.Configuration);
builder.Services.AddApiDocumentation();
builder.Services.AddUserManagement();

var app = builder.Build();

app.UseApiPipeline();
app.MapAuthEndpoints();
app.MapUserEndpoints();

app.Run();
