using System;
using ASI.Basecode.Data.Models;
using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IGenreService
    {
        List<GenreViewModel> GetGenres();
        void AddGenre(GenreViewModel model);
        void UpdateGenre(GenreViewModel model);
        void DeleteGenre(int genreId);
        GenreViewModel GetGenreById(int genreId);   
        (List<GenreViewModel> Genres, int TotalCount) GetGenresPaginated(int page, int pageSize);
    }
}