using Demo.DAL.Data;
using Demo.DAL.Models;
using Demo.pl.Services;
using Drmo.BLL.Interfaces;
using Drmo.BLL.Repositories;
using Drmo.BLL;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Demo.pl.Helper;

namespace Demo.pl
{
    public class Program
    {
        // Entry Point
        public static void Main(string[] args)
        {
            var Builder = WebApplication.CreateBuilder(args);


            #region Configer Sevices That Allow Dependancy Injection 

            Builder.Services.AddControllersWithViews();

            Builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(Builder.Configuration.GetConnectionString("DefaultConnection"));

            });

            Builder.Services.AddScoped<DepartmentRepository>();


            Builder.Services.AddScoped<EmployeeRepository>();

            Builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            Builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            Builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            Builder.Services.AddScoped<IScopedServices, ScopedServices>();
            Builder.Services.AddTransient<ITransientServices, TransientServices>();
            Builder.Services.AddSingleton<ISingletonServices, SingletonServices>();

            Builder.Services.AddAutoMapper(M => M.AddProfile(new MapProfile()));

            Builder.Services.AddIdentity<ApplicationUsers, IdentityRole>()
                    .AddEntityFrameworkStores<AppDbContext>()
                    .AddDefaultTokenProviders();

            Builder.Services.ConfigureApplicationCookie(config =>
            {
                config.LoginPath = "/Account/SignIn";

            });
            #endregion



            #region Configer HTTP Request Pipeline Or Middlewares

            var app = Builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
            #endregion

            app.Run();


        }
    }
}
