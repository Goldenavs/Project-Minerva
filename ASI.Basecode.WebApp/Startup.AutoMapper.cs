using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ASI.Basecode.WebApp
{
    internal partial class StartupConfigurer
    {
        private readonly ILoggerFactory _loggerFactory;

        internal StartupConfigurer(ILoggerFactory loggerFactory)
        {
            _loggerFactory = loggerFactory;
        }

        private readonly ILoggerFactory _loggerFactory;

        internal StartupConfigurer(ILoggerFactory loggerFactory)
        {
            _loggerFactory = loggerFactory;
        }

        private void ConfigureAutoMapper()
        {
            this._services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<AutoMapperProfileConfiguration>();
            });
        }

        private class AutoMapperProfileConfiguration : Profile
        {
            public AutoMapperProfileConfiguration()
            {
                CreateMap<UserViewModel, User>();
            }
        }
    }
}