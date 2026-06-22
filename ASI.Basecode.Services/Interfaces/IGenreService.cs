using ASI.Basecode.Data.Models;
using System.Collections.Generic;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IGenreService
    {
        List<Genre> GetAllGenres();
    }
}