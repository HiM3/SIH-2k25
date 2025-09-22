using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SoapCore;
using SIH.Contracts.Soap.Interfaces;
using SIH.Infrastructure;
using SIH.Infrastructure.Persistence;
using SIH.Api.Soap.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddSoapCore();

builder.Services.AddHealthChecks().AddDbContextCheck<SIHDbContext>(name: "db");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapHealthChecks("/health");
    endpoints.UseSoapEndpoint<IUserService>(
        "/soap/UserService.svc",
        new SoapEncoderOptions(),
        SoapSerializer.XmlSerializer);
});

app.Run();