using System.Collections.Generic;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IPersonService
    {
        void AddPerson(PersonViewModel model);
        List<PersonViewModel> GetPeople();
        void EditPerson(PersonViewModel model);
        void DeletePerson(string id);
        PersonViewModel ViewPerson(string id);
    }
}
