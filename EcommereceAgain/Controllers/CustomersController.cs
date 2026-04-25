using EcommereceAgain.Models;
using EcommereceAgain.Repo.IRepo;
using Microsoft.AspNetCore.Mvc;

namespace EcommereceAgain.Controllers
{
    public class CustomersController : Controller
    {
        readonly ICustomerRepo _cutomerRepo;
        public CustomersController(ICustomerRepo cutomerRepo)
        {
            _cutomerRepo = cutomerRepo;
        }
        public IActionResult Index()
        {
            var data = _cutomerRepo.GetAll();
            return View(data);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _cutomerRepo.Add(customer);
                _cutomerRepo.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }
        public IActionResult Edit(int id)
        {
            var data = _cutomerRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }
        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _cutomerRepo.Update(customer);
                _cutomerRepo.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }
        public IActionResult Delete(int id)
        {
            var data = _cutomerRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }
        [HttpPost]
        public IActionResult Delete(Customer customer)
        {
            _cutomerRepo.Delete(customer);
            _cutomerRepo.Save();
            return RedirectToAction(nameof(Index));
        }
        }
}
