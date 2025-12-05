using MilitaryCharity.Api.Extensions;
using MilitaryCharity.Api.Services;
using MilitaryCharity.Application;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Infrastructure;
using System.IdentityModel.Tokens.Jwt;

var builder = WebApplication.CreateBuilder(args);

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSignalR();
builder.Services.AddSingleton<INotificationPublisher, HubNotificationPublisher>();

builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();

app.ConfigurePipeline();

app.Run();
