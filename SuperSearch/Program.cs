
using Microsoft.Extensions.Options;
using SuperSearch.Models;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SuperSearch.Models;
using Microsoft.AspNetCore.Http.Features;
using SuperSearch.Repository;

namespace SuperSearch
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddSingleton<JwtTokenService>();
            builder.Services.AddScoped<SaveSearchHistory>(); 
            builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                    };
                });


            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<IBikeRepository, BikeRepository>();

            //builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

            builder.Services.AddScoped<IAdminRepository, AdminRepository>();

            builder.Services.AddScoped<IBikeSearchRepository, BikeSearchRepository>();

            builder.Services.AddScoped<ILoginRepository, LoginRepository>();

            builder.Services.AddScoped<IReportRepository, ReportRepository>();

            builder.Services.AddScoped<IUserRepository, UserRepository>();

            builder.Services.AddScoped<IUserCRUDRepository, UserCRUDRepository>();





            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAllOrigins",
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                               .AllowAnyMethod()
                               .AllowAnyHeader(); // Allows headers like "content-type"
                    });
            });

            builder.Services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10MB
            });

            var app = builder.Build();

            builder.Services.AddAuthorization();

            app.UseAuthentication();
            app.UseAuthorization();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStaticFiles();
            app.UseHttpsRedirection();

            app.UseAuthentication();


            app.UseAuthorization();


            app.UseCors("AllowAllOrigins");

            app.MapControllers();

            app.Run();
        }
    }
}
