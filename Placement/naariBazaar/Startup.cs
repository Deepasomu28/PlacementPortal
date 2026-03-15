using naariBazaar.Filters;
using naariBazaar.Helper;
using naariBazaar.Models;
using Core.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Rotativa.AspNetCore;


namespace naariBazaar
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        [Obsolete]
        public void ConfigureServices(IServiceCollection services)
        {
            //  StripeConfiguration.ApiKey = Configuration.GetValue<string>("StripeSettings:SecretKey");
            #region Razor Compillation
            services.AddRazorPages().AddRazorRuntimeCompilation();
            #endregion

            #region Session
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.MinimumSameSitePolicy = SameSiteMode.Strict;
                options.Secure = CookieSecurePolicy.None;
                options.HttpOnly = Microsoft.AspNetCore.CookiePolicy.HttpOnlyPolicy.None;
            });

            services.AddSession(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.None;
                options.Cookie.IsEssential = true;
            });
            services.AddControllersWithViews()
             .AddSessionStateTempDataProvider();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddHttpClient("HttpClient");
            services.AddScoped<GlobalData>();
            services.AddScoped<CookieManager>();
            services.AddScoped<SessionManager>();

            //services.AddScoped<IStripeAppService, StripeAppService>();
            //services.AddScoped<Stripe.ChargeService>();
            //services.AddScoped<Stripe.CustomerService>();
            //services.AddScoped<Stripe.TokenService>();

            #endregion


            #region Singleton
            var logSettings = Configuration.GetSection("LogInfo");
            services.Configure<LogInfo>(logSettings);

            services.AddSingleton<IConfiguration>(Configuration);
            #endregion

            #region Action Filter configuration
            services.AddScoped<CustomExceptionFilterAttribute>();
            services.AddScoped<AuthorizeActionFilter>();
            services.AddScoped<SessionTimeoutFilter>();
            //   services.AddScoped<HostActionFilter>();

            #endregion

            // Add Stripe Infrastructure
            #region JWT Token configurations
            var jwtSettingSection = Configuration.GetSection("JwtSetting");
            services.Configure<JwtSetting>(jwtSettingSection);

            JwtSetting jwtSeting = jwtSettingSection.Get<JwtSetting>();
            byte[] keyByteArray = Encoding.ASCII.GetBytes(jwtSeting.SecretKey);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidAudience = "",
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(keyByteArray),
                    ValidateLifetime = true,
                    ValidateIssuer = true,
                    ValidIssuer = jwtSeting.Issuer,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Add("Token-Expired", "true");
                        }
                        return Task.CompletedTask;
                    }
                };
            });
            #endregion

            var hostConnectionSection = Configuration.GetSection("CORSHosts");

            List<string> allowedHosts = new List<string>();
            foreach (var child in hostConnectionSection.GetChildren())
            {
                allowedHosts.Add(child.Value);
            }

            services.AddCors(options =>
            {
                options.AddPolicy("localCors",
                builder =>
                {
                    builder.WithOrigins(allowedHosts.ToArray())
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            string basePath = Configuration.GetValue<string>("BasePath");

            if (!string.IsNullOrEmpty(basePath))
            {
                app.UsePathBase(basePath);
            }

            app.UseSession();

            RotativaConfiguration.Setup(env.WebRootPath, "Rotativa");

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHttpsRedirection();
                app.UseHsts();
            }

            app.Use(async (context, next) =>
            {
                await next();
                if (context.Response.StatusCode == 404)
                {
                    context.Request.Path = "/error";
                    await next();
                }
            });


            app.UseStaticFiles();

            if (!string.IsNullOrEmpty(basePath))
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    RequestPath = basePath
                });
            }
            else
            {
                app.UseStaticFiles();
            }

            app.UseRouting();


            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            app.UseCors("AllowAllOrigins");
        }
    }
}
