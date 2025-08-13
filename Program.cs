
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using System.Data;
using System.Text;
using TechnologyKeeda.BookShop.API.Data;
using TechnologyKeeda.BookShop.API.Mappers;
using TechnologyKeeda.BookShop.API.Services;

namespace TechnologyKeeda.BookShop.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlOptions => sqlOptions.UseNetTopologySuite()));
            // Add services to the container.          

            builder.Services.AddIdentity<IdentityUser, IdentityRole>().
            AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
            builder.Services.AddScoped<IDbInitial, DbInitial>();
            builder.Services.AddSingleton<GeometryFactory>(NtsGeometryServices.Instance.CreateGeometryFactory(srid:4326));


            builder.Services.AddSingleton(options=> 
            new AutoMapper.MapperConfiguration(cfg =>
            {
                var geometry  =options.GetRequiredService<GeometryFactory>();
                cfg.AddProfile(new BookshopMapper(geometry));
            }).CreateMapper());
       

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).
                AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey
                       (Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))

                    };
                });

            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(p =>
                {
                    var front_end = builder.Configuration.GetValue<string>("frontend_url");
                    p.WithOrigins(front_end).AllowAnyMethod().AllowAnyHeader()
                    .WithExposedHeaders(new string[] { "totalAmountOfRecords" });
                });
            });
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddScoped<IUtilityService, UtilityService>();

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("IsAdmin", policy => policy.RequireClaim("role", "admin"));
            });




            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            DataSeeding();

            void DataSeeding()
            {
                using (var scope = app.Services.CreateScope())
                {
                    var _dbRepo = scope.ServiceProvider.GetRequiredService<IDbInitial>();
                    _dbRepo.Seed();
                }
            }




            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
