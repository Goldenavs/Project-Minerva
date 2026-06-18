using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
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

        private void ConfigureAutoMapper()
        {
            //this._services.AddAutoMapper(typeof(AutoMapperProfileConfiguration));

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfileConfiguration>();
            }, NullLoggerFactory.Instance);

            this._services.AddSingleton(config.CreateMapper());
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