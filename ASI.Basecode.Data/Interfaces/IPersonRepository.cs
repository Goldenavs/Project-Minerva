using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IPersonRepository
    {
        IQueryable<Person> GetPeople();
        bool PersonExists(string personId);
        void AddPerson(Person person);
        void EditPerson(Person person);
        void DeletePerson(string personId);
        Person GetPersonById(string personId);
    }
}
