using LibraryManagementSystemAPI.Data;
using LibraryManagementSystemAPI.Repositories;
using LibraryManagementSystemAPI.Repositories.Interface;
using LibraryManagementSystemAPI.Services;
using LibraryManagementSystemAPI.Services.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

namespace LibraryManagementSystemAPI {
    public class Program {
        public static async Task Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            //register DB
            builder.Services.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString(
                    "DefaultConnection"), sqlOptions => {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                    }
                )
            );

            //register ID services
            builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<LibraryDbContext>();

            //Add auth services
            builder.Services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options => {
                options.TokenValidationParameters = new TokenValidationParameters {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["jwt:Issuer"],
                    ValidAudience = builder.Configuration["jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["jwt:Key"]!))
                };
            });

            builder.Services.AddAuthorization();

            builder.Services.AddScoped<IAuthServices, AuthServices>();
            builder.Services.AddScoped<IBookServices, BookServices>();
            builder.Services.AddScoped<IBookRepository, BookRepository>();

            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen(options => {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token to authorize."

                });
                options.AddSecurityRequirement((doc) => new OpenApiSecurityRequirement {
                    [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
                });
            });

            //lowercase links
            builder.Services.AddRouting(options => {
                options.LowercaseUrls = true;
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment()) {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            using (var scope = app.Services.CreateScope()) {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                await SeedRoles(roleManager, app);
            }

            app.Run();
        }

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager, WebApplication app) {
            try {
                if (!await roleManager.RoleExistsAsync("Admin")) {
                    var result = await roleManager.CreateAsync(new IdentityRole("Admin"));
                    if (!result.Succeeded) {
                        app.Logger.LogError("Failed to create 'Admin' role: {Errors}",
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
                if (!await roleManager.RoleExistsAsync("User")) {
                    var result = await roleManager.CreateAsync(new IdentityRole("User"));
                    if (!result.Succeeded) {
                        app.Logger.LogError("Failed to create 'User' role: {Errors}",
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex) {
                app.Logger.LogError(ex, "An exception occurred while seeding Identity roles.");
            }
        }
    }
}
