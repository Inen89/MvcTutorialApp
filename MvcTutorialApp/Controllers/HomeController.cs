using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcTutorialApp.Models;

namespace MvcTutorialApp.Controllers
{
    public class HomeController : Controller
    {
        private static List<ContactViewModel> _contacts = new();
        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Message = "Tekst przekazany przez model"
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        //GET
        public IActionResult Contact()
        {
            var pageModel = new ContactPageViewModel { Contacts = _contacts };
            return View(pageModel);
        }

        //Post
        [HttpPost]
        public IActionResult Contact(ContactPageViewModel pageModel)
        {
            // Dodanie do listy kontaktów
            _contacts.Add(pageModel.Form);

            // Komunikat pod formularzem
            ViewBag.Message = $"Dziêkujemy, {pageModel.Form.Name}!";

            //Przekazujemy zaktualizowan¹ listê
            pageModel.Contacts = _contacts;

            return View(pageModel);
        }

        [HttpPost]
        public IActionResult DeleteContact(int index)
        {
            if(index >= 0 && index < _contacts.Count)
            {
                _contacts.RemoveAt(index);
            }

            var pageModel = new ContactPageViewModel
            {
                Contacts = _contacts
            };

            return RedirectToAction("Contact");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
