using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using project.Interfaces;
using project.MapperConfiguration;
using project.Models;
using project.Repositories;
using project.Repository;
using project.Services;
using project.UnitOfWorks;
using System.Text;
using System.Text.Json.Serialization;

namespace project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<AmazonCloneDBContext>(options =>
                options.UseLazyLoadingProxies().UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddDbContext<AmazonCloneDBContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.CommandTimeout(300)
                );

            });

            // CORS configuration
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // Add Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                  .AddEntityFrameworkStores<AmazonCloneDBContext>()
                  .AddDefaultTokenProviders();

            // JWT Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
  .AddJwtBearer(options =>
  {
      options.SaveToken = true;
      options.RequireHttpsMetadata = false;
      options.TokenValidationParameters = new TokenValidationParameters
      {
          ValidateIssuer = true,
          ValidIssuer = builder.Configuration["JWT:IssuerIP"],

          ValidateAudience = true,
          ValidAudience = builder.Configuration["JWT:AudianceIP"],

          ValidateLifetime = true, // ✅ مهم عشان يتحقق من صلاحية التوكن

          ValidateIssuerSigningKey = true, // ✅ مهم جدًا عشان يتحقق من التوقيع

          IssuerSigningKey = new SymmetricSecurityKey(
              Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"])
          ),

          ClockSkew = TimeSpan.Zero, // ✅ يمنع التأخير اللي ممكن يسبب رفض التوكن
             RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
      };
  });

            

            builder.Services.AddAuthorization();
            builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
            builder.Services.AddHttpClient<ChatbotService>();
            builder.Services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = 104857600; // 100 MB
            });

            builder.WebHost.ConfigureKestrel(options =>
            {
                options.Limits.MaxRequestBodySize = 104857600; // 100 MB
            });


            //// Add AutoMapper configurations
            builder.Services.AddAutoMapper(typeof(MapConfig));
            builder.Services.AddAutoMapper(typeof(PaymentMapConfig));
            builder.Services.AddAutoMapper(typeof(WishlistMapConfig), typeof(OrderMapConfig));


            // Add AutoMapper configurations
            //builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            // Add controllers and Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<ChatbotService>();
      builder.Services.AddScoped<DeliveryRepository>();

      // Add scoped services
      builder.Services.AddScoped<UnitOfWork>();
            builder.Services.AddScoped<CategoryRepository>();
            builder.Services.AddScoped<ProductRepository>();
            builder.Services.AddScoped<SubCategoryRepository>();
            builder.Services.AddScoped<UserRepository>();
            builder.Services.AddScoped<ProductImageRepository>();
            builder.Services.AddScoped<EmailService>();
            builder.Services.AddScoped<PaymentRepository>();
            builder.Services.AddScoped<PayPalService>();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
            builder.Services.AddScoped<IShippingRepository, ShippingRepository>();
            builder.Services.AddScoped<CartRepository>();
            builder.Services.AddScoped<ReviewRepository>();
            builder.Services.AddScoped<WishlistRepository>();
            builder.Services.AddScoped<OrderRepository>();
            //builder.AddScoped<UserRepository>();

            builder.Services.AddScoped<IRefundService, RefundService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                });
            }
            app.UseStaticFiles();
            app.UseCors("AllowSpecificOrigin");
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
