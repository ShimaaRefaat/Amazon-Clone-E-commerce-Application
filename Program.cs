
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using project.Interfaces;
using project.MapperConfiguration;
using project.Models;
using project.Repositories;
using project.Repository;
using project.Services;
using project.UnitOfWorks;
using System.Text;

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


            //cors
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });
            //end cors


            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                  .AddEntityFrameworkStores<AmazonCloneDBContext>()
                  .AddDefaultTokenProviders();

            //jwt
            builder.Services.AddAuthentication(options =>{
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer( options => {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JWT:IssuerIP"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:AudianceIP"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"]))
                };
               
            });

            builder.Services.AddAuthorization();

            builder.Services.AddAutoMapper(typeof(MapConfig));

            builder.Services.AddAutoMapper(typeof(PaymentMapConfig));

            builder.Services.AddAutoMapper(typeof(WishlistMapConfig), typeof(OrderMapConfig));



            builder.Services.AddControllers();
           


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<UnitOfWork>();
            builder.Services.AddScoped<CategoryRepository>();
            builder.Services.AddScoped<ProductRepository>();
            builder.Services.AddScoped<SubCategoryRepository>();
            builder.Services.AddScoped<UserRepository>();
            builder.Services.AddScoped<EmailService>();

            builder.Services.AddScoped<PaymentRepository>();
            builder.Services.AddScoped<PayPalService>();
            builder.Services.AddHttpClient(); 
            builder.Services.AddScoped<PayPalService>();
            builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
            builder.Services.AddScoped<IShippingRepository, ShippingRepository>();

            builder.Services.AddScoped<CartRepository>();
            builder.Services.AddScoped<ReviewRepository>();
            builder.Services.AddScoped<WishlistRepository>();
            builder.Services.AddScoped<OrderRepository>();
            //builder.AddScoped<UserRepository>();
           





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
