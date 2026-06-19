using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.Manager;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _repository;
        private readonly IMapper _mapper;

        public PersonService(IPersonRepository repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public void AddPerson(PersonViewModel model)
        {
            var person = new Person();
            _mapper.Map(model, person);
            person.CreatedAt = DateTime.UtcNow;
            _repository.AddPerson(person);
        }

        public List<PersonViewModel> GetPeople()
        {
            var people = _repository.GetPeople();
            return people.Select(p => _mapper.Map<PersonViewModel>(p)).ToList();
        }

        public void EditPerson(PersonViewModel model)
        {
            var person = _repository.GetPersonById(model.Id);
            if (_repository.PersonExists(model.Id))
            {
                _mapper.Map(model, person);
                person.UpdatedAt = DateTime.UtcNow;
                _repository.EditPerson(person);
            }
        }
        public void DeletePerson(string id)
        {
            if (_repository.PersonExists(id))
            {
                _repository.DeletePerson(id);
            }
        }
        public PersonViewModel ViewPerson(string id)
        {
            var person = _repository.GetPersonById(id);
            if (person != null)
            {
                var personViewModel = _mapper.Map<PersonViewModel>(person);
                return personViewModel;
            }
            return null;
        }
    }
}
