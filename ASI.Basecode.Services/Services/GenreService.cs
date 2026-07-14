using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Services.Services
{
    public class GenreService : IGenreService
    {
        private readonly IConfiguration _configuration;
        private readonly IGenreRepository _genreRepository;

        public GenreService(IConfiguration configuration, IGenreRepository genreRepository)
        {
            _configuration = configuration;
            _genreRepository = genreRepository;
        }

        public List<GenreViewModel> GetGenres()
        {
            var genres = _genreRepository.GetGenres().ToList();
            return genres.Select(g => new GenreViewModel
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description
            }).ToList();
        }

        public (List<GenreViewModel> Genres, int TotalCount) GetGenresPaginated(int page, int pageSize)
        {
            var query = _genreRepository.GetGenres();
            var totalCount = query.Count();
            var genres = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new GenreViewModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description
                })
                .ToList();
            return (genres, totalCount);
        }

        public void AddGenre(GenreViewModel model)
        {
            var genre = new Genre
            {
                Name = model.Name,
                Description = model.Description
            };
            _genreRepository.AddGenre(genre);
        }

        public void UpdateGenre(GenreViewModel model)
        {
            var genre = _genreRepository.GetGenreById(model.Id);
            if (genre != null)
            {
                genre.Name = model.Name;
                genre.Description = model.Description;
                _genreRepository.UpdateGenre(genre);
            }
        }

        public void DeleteGenre(int genreId)
        {
            var genre = _genreRepository.GetGenreById(genreId);
            if (genre != null)
            {
                _genreRepository.DeleteGenre(genre);
            }
        }

        public GenreViewModel GetGenreById(int genreId)
        {
            var genre = _genreRepository.GetGenreById(genreId);
            if (genre == null) return null;

            return new GenreViewModel
            {
                Id = genre.Id,
                Name = genre.Name,
                Description = genre.Description
            };
        }
    }
}