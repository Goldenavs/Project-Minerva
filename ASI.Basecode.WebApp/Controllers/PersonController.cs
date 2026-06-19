using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ASI.Basecode.WebApp.Controllers
{
    public class PersonController : Controller
    {
        private readonly ILogger<PersonController> _logger;
        private readonly IPersonService _personService;
        private readonly IMapper _mapper;

        
        public PersonController(ILogger<PersonController> logger, IPersonService personService, IMapper mapper)
        {
            _logger = logger;
            _personService = personService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var people = _personService.GetPeople().ToList();
            return View(people);
        }

        [HttpGet]
        public IActionResult AddPerson()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddPerson(PersonViewModel model)
        {
            model.Id = Guid.NewGuid().ToString();
            _personService.AddPerson(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult EditPerson(string id)
        {
            var person = _personService.ViewPerson(id);
            if (person == null)
            {
                return NotFound();
            }
            return View(person);
        }

        [HttpPost]
        public IActionResult EditPerson(PersonViewModel model)
        {
            _personService.EditPerson(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ViewPerson(string id)
        {
            var person = _personService.ViewPerson(id);
            if (person == null)
            {
                return NotFound();
            }
            return View(person);
        }

        [HttpPost]
        public IActionResult DeletePerson(string id)
        {
            _personService.DeletePerson(id);
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}