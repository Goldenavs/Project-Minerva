using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Basecode.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Repositories
{
    public class GenreRepository : BaseRepository, IGenreRepository
    {
        public GenreRepository(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {

        }

        public IQueryable<Genre> GetGenres()
        {
            return this.GetDbSet<Genre>();
        }

        public void AddGenre(Genre genre)
        {
            this.GetDbSet<Genre>().Add(genre);
            UnitOfWork.SaveChanges();
        }

        public void UpdateGenre(Genre genre)
        {
            this.GetDbSet<Genre>().Update(genre);
            UnitOfWork.SaveChanges();
        }

        public void DeleteGenre(Genre genre)
        {
            this.GetDbSet<Genre>().Remove(genre);
            UnitOfWork.SaveChanges();
        }

        public bool GenreExists(int id)
        {
            return this.GetDbSet<Genre>().Any(x => x.Id == id);
        }

        public Genre GetGenreById(int id)
        {
            return this.GetDbSet<Genre>().FirstOrDefault(x => x.Id == id);
        }
    }
}