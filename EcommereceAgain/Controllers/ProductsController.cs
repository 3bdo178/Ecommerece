using EcommereceAgain.Models;
using EcommereceAgain.Repo.IRepo;
using Microsoft.AspNetCore.Mvc;

namespace EcommereceAgain.Controllers
{
    public class ProductsController : Controller
    {
        readonly IProductRepo _productRepo;
        public ProductsController(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }
        public IActionResult Index()
        {
            var data = _productRepo.GetAll();
            return View(data);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _productRepo.Add(product);
                _productRepo.Save();
                return RedirectToAction(nameof(Index));
            }
                return View(product);
        }
        public IActionResult Edit(int Id)
        {
            var product = _productRepo.GetById(Id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _productRepo.Update(product);
                _productRepo.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        public IActionResult Delete(int Id)
        {
            var product = _productRepo.GetById(Id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        public IActionResult Delete(Product product)
        {
            _productRepo.Delete(product);
            _productRepo.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}