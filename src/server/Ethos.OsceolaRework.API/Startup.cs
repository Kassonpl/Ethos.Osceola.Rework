using System.Collections.Generic;
using Ethos.Authentication;
using Ethos.DataHelper;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using NLog.Extensions.Logging;

namespace Ethos.OsceolaRework.API;

public static class Startup
{
    public static void AddApi(this IHostApplicationBuilder builder)
    {
        builder.Services.AddLogging(logging => logging.AddNLog(builder.Configuration));
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddCors(opts => opts.AddDefaultPolicy(policy => policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyOrigin())
        );

        builder.Services.AddEthosAuthentication(builder.Configuration);
        builder.Services.AddEthosDbHelper(builder.Configuration);

        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = $"Ethos.OsceolaRework.API - - {builder.Configuration[HostDefaults.EnvironmentKey]}", Version = "v1" });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { In = ParameterLocation.Header, Description = "Please enter JWT with Bearer into field", Name = "Authorization", Type = SecuritySchemeType.ApiKey });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement()
            {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,

                        },
                        new List<string>()
                    }
            });
        });

        // Configure Health Check
        builder.Services.AddHealthChecks()
            .AddCheck("Ethos.OsceolaRework", () => HealthCheckResult.Healthy("Ethos.OsceolaRework is healthy.")
            );
    }

    public static void Configure(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseSwagger();
        app.UseSwaggerUI(c => c.SwaggerEndpoint("v1/swagger.json", "OsceolaRework.API v1"));

        app.UseMiddleware<ErrorHandlingMiddleware>();

        app.UseCors();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();

            endpoints.MapHealthChecks("/health", new HealthCheckOptions
            {
                Predicate = x => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });
        });
    }
}
