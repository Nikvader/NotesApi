using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NotesApplication;
using NotesApplication.Common.Mapping;
using NotesApplication.Interfaces;
using NotesPersistence;
using NotesWebApi.Middleware;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Reflection;
using NotesWebApi.Services;



namespace NotesWebApi
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration) => Configuration = configuration;

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAutoMapper(config =>
            {
                config.AddProfile(new AssemblyMappingProfile(Assembly.GetExecutingAssembly()));
                config.AddProfile(new AssemblyMappingProfile(typeof(INotesDbContext).Assembly));
            });

            services.AddApplication();
            services.AddPersistence(Configuration);
            services.AddControllers();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyHeader();
                    policy.AllowAnyMethod();
                    policy.AllowAnyOrigin();
                });
            });

            //services.AddAuthentication(config =>
            //{
            //    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //})
            //    .AddJwtBearer("Bearer", options =>
            //    {
            //        options.Authority = "https://localhost:7086";
            //        options.Audience = "NotesWebAPI";
            //        options.RequireHttpsMetadata = false;
            //    });


            services.AddAuthentication(config =>
            {
                config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer("Bearer", options =>
            {
                options.Authority = "https://localhost:7086";
                options.Audience = "NotesWebAPI";
                options.RequireHttpsMetadata = false;

                // ОТКЛЮЧЕНИЕ ПРОВЕРКИ ПОДПИСИ ДЛЯ ТЕСТОВ
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = false, // Отключаем проверку подписи
                    SignatureValidator = (token, parameters) => new JwtSecurityToken(token), // Пропускаем валидацию подписи
                    ValidateIssuer = false, // Можно также отключить проверку издателя
                    ValidateAudience = false, // Можно также отключить проверку аудитории
                    ValidateLifetime = false,
                };

                // ДОБАВИМ ЛОГИРОВАНИЕ:
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Headers["Authorization"].FirstOrDefault();
                        Console.WriteLine($"[JWT] Token received: {token?.Substring(0, Math.Min(50, token?.Length ?? 0))}...");
                        return Task.CompletedTask;
                    },

                    OnTokenValidated = context =>
                    {
                        Console.WriteLine($"[JWT] Token validated successfully");
                        Console.WriteLine($"[JWT] User: {context.Principal?.Identity?.Name}");
                        return Task.CompletedTask;
                    },

                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"[JWT] Authentication failed: {context.Exception.Message}");
                        Console.WriteLine($"[JWT] Exception: {context.Exception.GetType()}");
                        return Task.CompletedTask;
                    },

                    OnChallenge = context =>
                    {
                        Console.WriteLine($"[JWT] Challenge triggered");
                        Console.WriteLine($"[JWT] Error: {context.Error}");
                        Console.WriteLine($"[JWT] ErrorDescription: {context.ErrorDescription}");
                        return Task.CompletedTask;
                    }
                };
            });


            services.AddVersionedApiExplorer(options => options.GroupNameFormat = "'v'V");
            services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
            services.AddSwaggerGen();


            services.AddApiVersioning();

            services.AddSingleton<ICurrentUserService, CurrentUserService> ();
            services.AddHttpContextAccessor();
        }


        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IApiVersionDescriptionProvider provider)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseCustomExceptionHandler();
            app.UseRouting();
            app.UseHttpsRedirection();
            app.UseCors("AllowAll");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSwagger();
            app.UseSwaggerUI(config =>
            {
                foreach(var description in provider.ApiVersionDescriptions)
                {
                    config.SwaggerEndpoint(
                        $"/swagger/{description.GroupName}/swagger.json",
                        description.GroupName.ToUpperInvariant());
                }
                config.RoutePrefix = string.Empty;
            });

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseApiVersioning();
        }
    }
}