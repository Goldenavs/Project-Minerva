using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace ASI.Basecode.WebApp
{
    internal partial class StartupConfigurer
    {
        private void ConfigureAutoMapper()
        {
            this._services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MinervaMapperProfile>();
            });
        }
    }

    public class MinervaMapperProfile : Profile
    {
        public MinervaMapperProfile()
        {
            CreateMap<PersonViewModel, Person>().ReverseMap();
            CreateMap<UserViewModel, User>().ReverseMap();           
        }
    }
}