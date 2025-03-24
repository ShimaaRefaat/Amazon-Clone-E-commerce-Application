
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using project.MapperConfiguration;
using project.Models;
using project.Repositories;
using project.Repository;
using project.Services;
using project.UnitOfWorks;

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

            builder.Services.AddAutoMapper(typeof(CategoryMapConfig),typeof(PaymentMapConfig));

            builder.Services.AddAutoMapper(typeof(CategoryMapConfig),typeof(WishlistMapConfig), typeof(OrderMapConfig));



            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<UnitOfWork>();
            builder.Services.AddScoped<CategoryRepository>();

            builder.Services.AddScoped<PaymentRepository>();
            builder.Services.AddScoped<PayPalService>();
            builder.Services.AddHttpClient(); 
            builder.Services.AddScoped<PayPalService>(); 


            builder.Services.AddScoped<IShippingRepository, ShippingRepository>();

            builder.Services.AddScoped<CartRepository>();
            builder.Services.AddScoped<ReviewRepository>();
            builder.Services.AddScoped<WishlistRepository>();
            builder.Services.AddScoped<OrderRepository>();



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

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
