using System;
using System.Linq;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models.Account;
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
            this._services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<AutoMapperProfileConfiguration>();
            });
        }

        private class AutoMapperProfileConfiguration : Profile
        {
            public AutoMapperProfileConfiguration()
            {
                CreateMap<UserViewModel, User>()
                    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedTime))
                    .ReverseMap()
                    .ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => src.CreatedAt));
                CreateMap<SignupViewModel, User>();

                // Book entity to View Model mapping
                CreateMap<Book, BookViewModel>()
                    .ForMember(dest => dest.Genre, opt => opt.MapFrom(src => src.Genre != null ? src.Genre.Name : null))
                    .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Copies != null ? src.Copies.Count(c => !c.IsDeleted) : 0))
                    .ForMember(dest => dest.AvailableCopies, opt => opt.MapFrom(src => src.Copies != null ? src.Copies.Count(c => c.Status == ASI.Basecode.Resources.Constants.Enums.BookStatus.Available && !c.IsDeleted) : 0))
                    .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.Copies != null && src.Copies.Any(c => c.Status == ASI.Basecode.Resources.Constants.Enums.BookStatus.Available && !c.IsDeleted)))
                    .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.ReplacementPrice));

                CreateMap<BookCopy, BookCopyViewModel>().ReverseMap();
                CreateMap<Genre, GenreViewModel>().ReverseMap();
                CreateMap<User, MemberSummaryItem>().ReverseMap();
                CreateMap<Loan, LoanViewModel>().ReverseMap();
                CreateMap<Fine, FineViewModel>().ReverseMap();
                CreateMap<Review, ReviewViewModel>().ReverseMap();
            }
        }
    }
}