using API.Filters;
using API.Middleware;
using Application.Services;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Core.Models;
using InfraStructure.Data;
using InfraStructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.OpenApi.Models;


namespace API
{
    public class Startup
    { 
        public IConfiguration configRoot
        {
            get;
        }
        public Startup(IConfiguration configuration)
        {
            configRoot = configuration;
        }
        public void ConfigureServices(IServiceCollection services)
        {
           // StripeConfiguration.ApiKey = configRoot.GetValue<string>("StripeSettings:SecretKey");

            var hostConnectionSection = configRoot.GetSection("CORSHosts");

            List<string> allowedHosts = new List<string>();
            foreach (var child in hostConnectionSection.GetChildren())
            {
                allowedHosts.Add(child.Value);
            }

            services.AddControllers();
            services.AddEndpointsApiExplorer();
            //services.AddSwaggerGen();
            services.AddSwaggerGen(c =>
            {
                //First we define the security scheme
                c.AddSecurityDefinition("Bearer", //Name the security scheme
                    new OpenApiSecurityScheme
                    {
                        Description = "Generate the Access token and drop it here.",
                        Type = SecuritySchemeType.Http, //We set the scheme type to http since we're using bearer authentication
                        Scheme = "bearer" //The name of the HTTP Authorization scheme to be used in the Authorization header. In this case "bearer".
                    });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement{
                        {
                            new OpenApiSecurityScheme{
                                Reference = new OpenApiReference{
                                    Id = "Bearer", //The name of the previously defined security scheme.
                                    Type = ReferenceType.SecurityScheme
                                }
                            },new List<string>()
                        }
                    });
            });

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

            #region Singleton
            var logSettings = configRoot.GetSection("LogInfo");
            services.Configure<LogInfo>(logSettings);

            services.AddScoped<CustomExceptionFilterAttribute>();
            services.AddScoped<ValidateModelAttribute>();
           
            services.AddControllers(options =>
            {
                options.Filters.Add<CustomExceptionFilterAttribute>(); // Register your custom exception filter here.
            });
            #endregion

            #region AutoMapper
            //services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            //var config = new MapperConfiguration(cfg =>
            //        cfg.CreateMap<SkillRequest, SkillInfo>()
            //    );
            #endregion

            #region Custom behaver
            services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);
            #endregion

            #region Interface mapping
            services.AddScoped<DatabaseContext>();
            services.AddScoped<IUserInterface, UserService>();
            services.AddScoped<UserRepository>();
            services.AddScoped<IRoleInterface, RoleService>();
            services.AddScoped<RoleRepository>();
            services.AddScoped<IProductInterface, ProductService>();
            services.AddScoped<ProductRepository>();
            services.AddScoped<ISupplierInterface, SupplierService>();
            services.AddScoped<SupplierRepository>();
            services.AddScoped<IStockInterface, StockService>();
            services.AddScoped<StockRepository>();
            services.AddScoped<IOrderInterface, OrderService>();
            services.AddScoped<OrderRepository>();
            services.AddScoped<ISettingInterface, SettingService>();
            services.AddScoped<SettingRepository>();
            services.AddScoped<INotificationInterface, NotificationService>();
            services.AddScoped<NotificationRepository>();
            services.AddScoped<IReportInterface, ReportService>();
            services.AddScoped<ReportRepository>();
            services.AddScoped<IDiscountInterface, DiscountService>();
            services.AddScoped<DiscountRepository>();
            #endregion

            services.AddHttpContextAccessor();
        }
        public void Configure(WebApplication app, IWebHostEnvironment env)
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
                app.UseHttpsRedirection();
            }

            app.UseCors("localCors");
             
            //app.UseCors("AllowAllOrigins");

            #region Adding middleware
            app.UseMiddleware<ApiRequestMiddleware>();
            #endregion

            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }

    }
}

