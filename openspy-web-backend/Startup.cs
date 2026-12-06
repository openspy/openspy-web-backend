using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using CoreWeb.Database;
using CoreWeb.Models;
using CoreWeb.Models.EA;
using CoreWeb.Repository;
using CoreWeb.Authentication;
using CoreWeb.Crypto;
using System.IO;
using StackExchange.Redis;
using Microsoft.AspNetCore.Mvc.Formatters;
using SendGrid;
using CoreWeb.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Microsoft.Extensions.Hosting;

namespace CoreWeb
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; set; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy("CoreService", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "CoreService"));
                }));
                options.AddPolicy("Presence", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "Presence"));
                }));
                options.AddPolicy("Persist", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "Persist") || (c.Type == "role" && c.Value == "ExternalReadOnly"));
                }));
                options.AddPolicy("CDKeyManage", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "CoreService"));
                }));

                options.AddPolicy("FESL", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "CoreService"));
                }));
                
                options.AddPolicy("GameManage", policy => policy.RequireClaim("role", "Admin"));
                options.AddPolicy("GroupManage", policy => policy.RequireClaim("role", "Admin"));

                options.AddPolicy("ProfileManage", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "Presence"));
                }));

                options.AddPolicy("UserManage", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "Presence"));
                }));

                options.AddPolicy("UserRegister", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "UserRegister"));
                }));

                options.AddPolicy("UserAuth", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "UserAuth"));
                }));

                options.AddPolicy("APIKeyManage", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin"));
                }));
                options.AddPolicy("GeoAccess", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "CoreService"));
                }));
                
                //external roles - PersistRead (granted read only persist & profile access)
                options.AddPolicy("PersistWrite", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "Persist"));
                }));
                options.AddPolicy("ProfileRead", policy => policy.RequireAssertion(context =>
                {
                    return context.User.HasClaim(c => (c.Type == "role" && c.Value == "Admin") || (c.Type == "role" && c.Value == "Presence") || (c.Type == "role" && c.Value == "ExternalReadOnly"));
                }));
            });
            services.AddAuthentication("ApiKeyAuth").AddScheme<ApiKeyAuthOpts, ApiKeyAuthHandler>("ApiKeyAuth", "ApiKeyAuth", opts => { });

            services.AddControllers(options =>
            {
                options.EnableEndpointRouting = false;
                options.OutputFormatters.RemoveType<HttpNoContentOutputFormatter>();
                options.Filters.Add<JsonExceptionFilter>();
            });

            // services.AddMvc(opt =>
            // {
            //     opt.EnableEndpointRouting = false;
            //     opt.OutputFormatters.RemoveType<HttpNoContentOutputFormatter>();
            //     opt.Filters.Add(typeof(JsonExceptionFilter));
            // }).SetCompatibilityVersion(CompatibilityVersion.Latest)
            // .AddNewtonsoftJson(options => {
            //     options.SerializerSettings.MaxDepth = 3;
            //     options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            // });

            var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .AddEnvironmentVariables();
            Configuration = builder.Build();
            services.AddSingleton<IConfiguration>(Configuration);

            var dbPoolSize = Configuration.GetValue<int>("DBPoolSize", 1024);
            services.AddDbContextPool<GameTrackerDBContext>(o => o.UseMySQL(Configuration.GetConnectionString("GameTrackerDB")), dbPoolSize);
            services.AddDbContextPool<GamemasterDBContext>(o => o.UseMySQL(Configuration.GetConnectionString("GamemasterDB")), dbPoolSize);
            services.AddDbContextPool<KeymasterDBContext>(o => o.UseMySQL(Configuration.GetConnectionString("KeymasterDB")), dbPoolSize);
            services.AddDbContextPool<PeerchatDBContext>(o => o.UseMySQL(Configuration.GetConnectionString("PeerchatDB")), dbPoolSize);


            var multiplexer = ConnectionMultiplexer.Connect(Configuration.GetConnectionString("redisCache"));
            
            services.AddSingleton<IConnectionMultiplexer>(provider => multiplexer);
            services.AddScoped<PresenceStatusDatabase, PresenceStatusDatabase>(c => new PresenceStatusDatabase(multiplexer));
            services.AddScoped<SessionCacheDatabase, SessionCacheDatabase>(c => new SessionCacheDatabase(multiplexer));
            services.AddScoped<GameCacheDatabase, GameCacheDatabase>(c => new GameCacheDatabase(multiplexer));
            services.AddScoped<GroupCacheDatabase, GroupCacheDatabase>(c => new GroupCacheDatabase(multiplexer));
            services.AddScoped<PeerchatCacheDatabase, PeerchatCacheDatabase>(c => new PeerchatCacheDatabase(multiplexer));

            services.AddScoped<IRepository<User, UserLookup>, UserRepository>();
            services.AddScoped<IRepository<Profile, ProfileLookup>, ProfileRepository>();
            services.AddScoped<IRepository<Game, GameLookup>, GameRepository>();
            services.AddScoped<IRepository<Group, GroupLookup>, GroupRepository>();
            services.AddScoped<IRepository<Session, SessionLookup>, AuthSessionRepository>();
            services.AddScoped<IRepository<Buddy, BuddyLookup>, BuddyRepository>();
            services.AddScoped<IRepository<Block, BuddyLookup>, BlockRepository>();
            services.AddScoped<IRepository<PresenceProfileStatus, PresenceProfileLookup>, PresenceProfileStatusRepository>();
            services.AddScoped<IRepository<PersistKeyedData, PersistKeyedDataLookup>, PersistKeyedDataRepository>();
            services.AddScoped<IRepository<PersistData, PersistDataLookup>, PersistDataRepository>();
            services.AddScoped<IRepository<CdKey, CdKeyLookup>, CdKeyRepository>();
            services.AddScoped<IRepository<UsermodeRecord, UsermodeLookup>, UsermodeRepository>();
            services.AddScoped<IRepository<ChanpropsRecord, ChanpropsLookup>, ChanpropsRepository>();
            services.AddScoped<IRepository<GlobalOpersRecord, GlobalOpersLookup>, GlobalOpersRepository>();
            services.AddScoped<IRepository<EntitledGameFeature, EntitledGameFeatureLookup>, GameFeatureRepository>();
            services.AddScoped<IRepository<ObjectInventoryItem, ObjectInventoryLookup>, ObjectInventoryRepository>();
            //ObjectInventoryRepository : IRepository<ObjectInventoryItem, ObjectInventoryLookup>

            services.AddScoped<IMQConnectionFactory, rmqConnectionFactory>(); //this means whenever its required, a connection will be made...
            services.AddScoped<ISnapShotDBContext, SnapShotDBContext>(c => new SnapShotDBContext(Configuration.GetConnectionString("snapshotDB")));
            services.AddScoped<IRepository<Snapshot, SnapshotLookup>, SnapShotRepository>();
            services.AddScoped<IRepository<PlayerProgress, PlayerProgressLookup>, PlayerProgressRepository>();
            services.AddScoped<IRepository<Leaderboard, LeaderboardLookup>, LeaderboardRepository>();

            services.AddSingleton<APIKeyProvider>(c => new APIKeyProvider(Configuration.GetValue<string>("APIKeyPrivateKey")));
            //weak RSA provider... 256 bit key length... due to GP max ticket length = 255 bytes...
            services.AddSingleton<PresencePreAuthProvider>(c => new PresencePreAuthProvider(Configuration.GetValue<string>("PresencePreAuthPrivateKey")));

            services.AddSingleton<ISendGridClient>(c => new SendGridClient(Configuration.GetValue<string>("SendGrid:Key")));
            services.AddScoped<EmailService>();


            services.AddSwaggerGenNewtonsoftSupport();
            services.AddSwaggerGen(c => {
                
                c.CustomSchemaIds( type => type.FullName );

                c.SwaggerDoc("v1", new OpenApiInfo { Title = "OpenSpy API", Version = "v1" });

                c.AddSecurityDefinition("ApiKeyAuth", new OpenApiSecurityScheme
                {
                    Name = "APIKey",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "ApiKeyAuth",
                    In = ParameterLocation.Header,
                    Description = "APIKey header."
                });


                // c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                //     {
                //         {
                //             new OpenApiSecurityScheme
                //             {
                //                 Reference = new OpenApiReference
                //                 {
                //                     Type = ReferenceType.SecurityScheme,
                //                     Id = "ApiKeyAuth"
                //                 },
                //                 Scheme = "ApiKeyAuth",
                //                 Name = "APIKey",
                //                 In = ParameterLocation.Header,

                //             },
                //             new List<string>()
                //         }
                //     });
            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IServiceProvider serviceProvider, ILoggerFactory loggerFactory)
        {
            app.UseAuthentication();
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.)
            app.UseSwaggerUI(c => {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "API");
            });

            app.UseMvc(routes =>
            {
                routes.MapRoute("v1", "/v1/{controller=Values}/{id?}");
            });
        }
    }
}
