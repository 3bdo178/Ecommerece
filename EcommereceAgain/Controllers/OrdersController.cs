using EcommereceAgain.Models;
using EcommereceAgain.Repo.IRepo;
using EcommereceAgain.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EcommereceAgain.Controllers
{
    public class OrdersController : Controller
    {
        readonly IOrderRepo _orderRepo;
        readonly IProductRepo _productRepo;
        readonly ICustomerRepo _customerRepo;
        public OrdersController(IOrderRepo orderRepo, IProductRepo productRepo, ICustomerRepo customerRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _customerRepo = customerRepo;
        }

        public IActionResult Index()
        {
            var orders = _orderRepo.GetAll();
            return View(orders);
        }
        public IActionResult Create()
        {
            var vm = new OrderVM
            {
                Customers = _customerRepo.GetAll(),
                OrderItems = _productRepo.GetAll().Select(p => new OrderItemVM
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    Price = p.Price,
                    Quantity = 0
                }).ToList()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Create(OrderVM vm)
        {
            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    CustomerId = vm.CustomerId,
                    OrderDate = vm.OrderDate,
                    TotalAmount = vm.OrderItems.Where(oi => oi.Quantity > 0).Sum(oi => oi.Price * oi.Quantity),
                    OrderItems = vm.OrderItems.Where(oi => oi.Quantity > 0).Select(oi => new OrderItem
                    {
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.Price
                    }).ToList()
                };
                _orderRepo.Add(order);
                _orderRepo.Save();
                return RedirectToAction(nameof(Index));
            }
            vm.Customers = _customerRepo.GetAll();
            vm.OrderItems = _productRepo.GetAll().Select(p => new OrderItemVM
            {
                ProductId = p.ProductId,
                ProductName = p.Name,
                Price = p.Price,
                Quantity = 0
            }).ToList();
            return View(vm);
        }
        public IActionResult Edit(int Id)
        {
            var order = _orderRepo.GetById(Id);
            if (order == null)
            {
                return NotFound();
            }
            var vm = new OrderVM
            {
                CustomerId = order.CustomerId,
                Customers = _customerRepo.GetAll(),
                OrderDate = order.OrderDate,
                OrderId = order.OrderId,
                OrderItems = order.OrderItems.Select(p => new OrderItemVM
                {
                    OrderItemId = p.OrderItemId,
                    ProductId = p.ProductId,
                    ProductName = p.Product.Name,
                    Price = p.UnitPrice,
                    Quantity = p.Quantity
                }).ToList()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Edit(OrderVM vm)
        {
            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    
                    OrderId = vm.OrderId.Value,
                    CustomerId = vm.CustomerId,
                    OrderDate = vm.OrderDate,
                    TotalAmount = vm.OrderItems.Where(oi => oi.Quantity > 0).Sum(oi => oi.Price * oi.Quantity),
                    OrderItems = vm.OrderItems.Where(oi => oi.Quantity > 0).Select(oi => new OrderItem
                    {
                        OrderItemId = oi.OrderItemId.Value,
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.Price
                    }).ToList()
                };
                _orderRepo.Update(order);
                _orderRepo.Save();
                return RedirectToAction(nameof(Index));
            }
            vm.Customers = _customerRepo.GetAll();
            vm.OrderItems = _productRepo.GetAll().Select(p => new OrderItemVM
            {
                ProductId = p.ProductId,
                Price = p.Price,
                ProductName = p.Name,
                Quantity = 0
            }).ToList();
            return View(vm);
        }
        public IActionResult Delete(int Id)
        {
            var order = _orderRepo.GetById(Id);
            if (order == null)
            {
                return NotFound();
            }
            var vm = new OrderVM
            {
                CustomerId = order.CustomerId,
                Customers = _customerRepo.GetAll(),
                OrderDate = order.OrderDate,
                OrderId = order.OrderId,
                OrderItems = order.OrderItems.Select(p => new OrderItemVM
                {
                    OrderItemId = p.OrderItemId,
                    ProductId = p.ProductId,
                    ProductName = p.Product.Name,
                    Price = p.UnitPrice,
                    Quantity = p.Quantity
                }).ToList()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Delete(OrderVM vm)
        {
            var order = _orderRepo.GetById(vm.OrderId.Value);
            _orderRepo.Delete(order);
            _orderRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
