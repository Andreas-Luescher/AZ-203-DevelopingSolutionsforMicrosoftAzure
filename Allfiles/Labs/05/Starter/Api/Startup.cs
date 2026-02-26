using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SimpleApi;

public class Startup
{
    // Replace the placeholder with the Application Insights instrumentation key created during the lab.
    private const string INSTRUMENTATION_KEY_PLACEHOLDER = "{REPLACE_WITH_INSTRUMENTATION_KEY}";

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        var instrumentationKey = Environment.GetEnvironmentVariable("APPINSIGHTS_INSTRUMENTATIONKEY");
        if (string.IsNullOrWhiteSpace(instrumentationKey))
        {
            instrumentationKey = INSTRUMENTATION_KEY_PLACEHOLDER;
        }

        if (!string.IsNullOrWhiteSpace(instrumentationKey) &&
            !string.Equals(instrumentationKey, INSTRUMENTATION_KEY_PLACEHOLDER, StringComparison.Ordinal))
        {
            services.AddApplicationInsightsTelemetry(instrumentationKey);
        }
        else
        {
            services.AddApplicationInsightsTelemetry();
        }

        services.AddControllers();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}
