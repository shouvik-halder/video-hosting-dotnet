// using Identity.Infrastructure;
// using Identity.Application;
// using Identity.API.Endpoints.Authentication;

// var builder = WebApplication.CreateBuilder(args);

// // Register services
// builder.Services
//         .AddApplication()
//         .AddInfrastructure(builder.Configuration);

// // Swagger (optional for now)
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddOpenApi();

// var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

// app.MapRegisterEndpoint();

// app.MapGet("/", () => "Identity Service Running");

// app.Run();

using Identity.Application;
using Identity.Host.Extensions;
using Identity.Host.Middlewares;
using Identity.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();
app.MapIdentityEndpoints();

app.Run();