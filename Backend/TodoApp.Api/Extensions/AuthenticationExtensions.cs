using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TodoApp.Application.Configurations;

public static class AuthenticationExtensions
{
    public static IHostApplicationBuilder AddJWTAuthentication(this IHostApplicationBuilder builder)
    {
        // bind options
        builder.Services.Configure<JWTConfiguration>(builder.Configuration.GetSection("Jwt"));

        // register concrete config access if you want direct injection of JWTConfiguration
        builder.Services.AddSingleton(sp =>
            sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<JWTConfiguration>>().Value);

        // resolve key now to ensure it's present at startup
        var jwtKey = builder.Configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
            throw new InvalidOperationException("Jwt:Key is not configured.");

        var keyBytes = Encoding.UTF8.GetBytes(jwtKey);
        var signingKey = new SymmetricSecurityKey(keyBytes);

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            // Note: if you want to read issuer/audience dynamically, resolve IOptions<JWTConfiguration> inside Events or using ConfigureOptions
            options.RequireHttpsMetadata = true;
            options.SaveToken = true;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,

                ValidateIssuer = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],

                ValidateAudience = true,
                ValidAudience = builder.Configuration["Jwt:Audience"],

                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30)
            };

            // Optional: add events for logging or more granular failure handling
            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = ctx =>
                {
                    // you can log ctx.Exception here if you have logger available
                    return Task.CompletedTask;
                },
                OnTokenValidated = ctx =>
                {
                    // additional validation (e.g., check user still exists) can go here
                    return Task.CompletedTask;
                }
            };
        });

        return builder;
    }
}