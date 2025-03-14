//using Newtonsoft.Json;
using CMSproject1.Models;
using CMSproject1.ViewModel;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//using MongoDB.Bson.IO;
using System.Text;
using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace CMSproject1.Controllers
{
    public class CargosController : Controller
    {
        CMStablesContext context;
        UserManager<IdentityUser> userManager;
        public CargosController(CMStablesContext context, UserManager<IdentityUser> userManager)
        {
            this.context = context;
            this.userManager = userManager;
        }
        // GET: CargosController
        public async Task<IActionResult> Index()
        {
            //var list = context.Cargos.Include(e=>e.CargoDetails).Include("CargoDetails.Products");
            var cargo = context.Cargos.ToList();
            string userId = userManager.GetUserId(User);
            if (User.IsInRole("Admin"))
            {
                return View(cargo);
            }
            else if (User.IsInRole("Customer"))
            {
                var customerCargo = cargo.Where(c => c.CustomerId == userId).ToList();
                return View(customerCargo);
            }
            return View(cargo);
        }

        // GET: CargosController/Details/5
        public ActionResult Details(int id)
        {
            //var list = context.Cargos.Find(id);
            var cargo = context.Cargos
               .Include(c => c.CargoDetails)
               .ThenInclude(cd => cd.Product) // To include related Product information
               .FirstOrDefault(c => c.CargoId == id); // Assuming CargoId is the primary key

            if (cargo == null)
            {
                return RedirectToAction(nameof(Index)); // Redirect to Index if no cargo is found
            }

            return View(cargo);
        }

        // GET: CargosController/Create
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: CargosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Cargo c)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //check session
            List<CargoViewModel> list = new List<CargoViewModel>(); // this is called data tip
            var cartData = HttpContext.Session.GetString("cart");
            if (cartData != null)
            {
                list = JsonConvert.DeserializeObject<List<CargoViewModel>>(cartData);
            }
            //add order
            c.BookingDate = DateTime.Now;
            c.BookingStatus = "Booked";
            c.EstimatedArrival = DateTime.Now.AddDays(7);
            c.CustomerId = userId;
            context.Cargos.Add(c);
            context.SaveChanges();
            //add foreach
            foreach (var item in list)
            {
                CargoDetail cargoDetail = new CargoDetail()
                {
                    CargoId = c.CargoId,
                    ProductId = item.ProductId,
                    TotalPrice = item.Price,
                    Quantity = item.Quantity
                };
                context.CargoDetails.Add(cargoDetail);

            }
            int recordsAffected = context.SaveChanges();
            if (recordsAffected > 0)
            {
                TempData["Message"] = "order added Successfully";
            }
            else
            {
                TempData["Message"] = "Order adding Failed";
            }
            return RedirectToAction(nameof(Index));

        }

        // GET: CargosController/Edit/5
        public ActionResult Edit(int id)
        {
            var cargo = context.Cargos.Find(id);
            return View(cargo);
        }

        // POST: CargosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Cargo cargo)
        {
            if (ModelState.IsValid)
            {
                context.Cargos.Update(cargo);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(cargo);
        }

        // GET: CargosController/Delete/5
        public ActionResult Delete(int id)
        {
            var cargo = context.Cargos.Find(id);
            if (User.IsInRole("Admin") || User.IsInRole("Employee"))
            {
                // Admin can change the status to In Transit or Delivered
                if (cargo.BookingStatus != "Cancelled")
                {
                    if (cargo.BookingStatus == "Booked")
                    {
                        cargo.BookingStatus = "In Transit"; // Change to In Transit (or any logic you prefer)
                    }
                    else if (cargo.BookingStatus == "In Transit")
                    {
                        cargo.BookingStatus = "Delivered"; // Change to Delivered
                    }
                    context.Update(cargo); // Update the entity
                    //return RedirectToAction(nameof(Index));
                }
            }
            else if (User.IsInRole("Customer"))
            {
                // Customer can only cancel the order
                if (cargo.BookingStatus != "Cancelled")
                {
                    cargo.BookingStatus = "Cancelled"; // Set status to Cancelled
                    context.Update(cargo); // Update the entity
                    //return RedirectToAction(nameof(Index));    
                }
            }

            // Save changes to the database
            int recordsAffected = context.SaveChanges();

            if (recordsAffected > 0)
            {
                TempData["Message"] = "Booking status updated successfully.";
            }
            else
            {
                TempData["Message"] = "Error updating the booking status.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: CargosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
