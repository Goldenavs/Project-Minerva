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
    public class PersonRepository : BaseRepository, IPersonRepository
    {
        public PersonRepository(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {

        }
        public IQueryable<Person> GetPeople()
        {
            return this.GetDbSet<Person>();
        }

        public bool PersonExists(string personId)
        {
            return this.GetDbSet<Person>().Any(x => x.Id == personId);
        }

        public void AddPerson(Person person)
        {
            this.GetDbSet<Person>().Add(person);
            UnitOfWork.SaveChanges();
        }

        public void EditPerson(Person person)
        {
            var existingPerson = this.GetDbSet<Person>().FirstOrDefault(x => x.Id == person.Id);
            if (existingPerson != null)
            {
                existingPerson.Name = person.Name;
                UnitOfWork.SaveChanges();
            }
        }
        public void DeletePerson(string personId)
        {
            var person = this.GetDbSet<Person>().FirstOrDefault(x => x.Id == personId);
            if (person != null)
            {
                this.GetDbSet<Person>().Remove(person);
                UnitOfWork.SaveChanges();
            }
        }
        public Person GetPersonById(string personId)
        {
            return this.GetDbSet<Person>().FirstOrDefault(x => x.Id == personId);
        }

    }
}
