using ASI.Basecode.Data;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Repositories;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.Services.Services;
using ASI.Basecode.WebApp.Authentication;
using ASI.Basecode.WebApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ASI.Basecode.WebApp
{
    // Other services configuration
    internal partial class StartupConfigurer
    {
        /// <summary>
        /// Configures the other services.
        /// </summary>
        private void ConfigureOtherServices()
        {
            // Framework
            this._services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            this._services.TryAddSingleton<IActionContextAccessor, ActionContextAccessor>();

            // Common
            this._services.AddScoped<TokenProvider>();
            this._services.TryAddSingleton<TokenProviderOptionsFactory>();
            this._services.TryAddSingleton<TokenValidationParametersFactory>();
            this._services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Services
            this._services.TryAddSingleton<TokenValidationParametersFactory>();
            this._services.AddScoped<IUserService, UserService>();
            this._services.AddScoped<IEmailService, EmailService>();
            this._services.AddScoped<IBookService, BookService>();
            this._services.AddScoped<IGenreService, GenreService>();
            this._services.AddScoped<IFineService, FineService>();
            this._services.AddScoped<ILoanService, LoanService>();
            this._services.AddScoped<IAdminLogService, AdminLogService>();
            this._services.AddScoped<IMemberService, MemberService>();
            this._services.AddScoped<ISystemSettingsService, SystemSettingsService>();
            this._services.AddScoped<IReportService, ReportService>();
            this._services.AddScoped<IDashboardService, DashboardService>();

            // Repositories
            this._services.AddScoped<IUserRepository, UserRepository>();
            this._services.AddScoped<IBookRepository, BookRepository>();
            this._services.AddScoped<IGenreRepository, GenreRepository>();
            this._services.AddScoped<IFineRepository, FineRepository>();
            this._services.AddScoped<ILoanRepository, LoanRepository>();
            this._services.AddScoped<IAdminLogRepository, AdminLogRepository>();
            this._services.AddScoped<ISystemSettingsRepository, SystemSettingsRepository>();
            this._services.AddScoped<IReportRepository, ReportRepository>();
            this._services.AddScoped<IReviewRepository, ReviewRepository>();

            // Manager Class
            this._services.AddScoped<SignInManager>();

            this._services.AddHttpClient();

            // Background Services
            this._services.AddHostedService<BackgroundServices.OverdueLoanBackgroundService>();
            this._services.AddHostedService<BackgroundServices.DueSoonLoanBackgroundService>();
        }
    }
}
