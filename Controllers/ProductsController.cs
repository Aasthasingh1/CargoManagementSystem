using CMSproject1.Models;
using CMSproject1.ViewModel;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authorization;

namespace CMSproject1.Controllers
{
    public class ProductsController : Controller
    {
        // GET: ProductsController
        CMStablesContext context;
        IConfiguration config;
        public ProductsController(CMStablesContext context, IConfiguration config)
        {
            this.context = context;
            this.config = config;
        }
        public ActionResult Index(string searchProperty, string searchQuery)
        {
            var products = context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(searchQuery) && !string.IsNullOrEmpty(searchProperty))
            {
                switch (searchProperty)
                {
                    case "ProductName":
                        products = products.Where(p => p.ProductName.Contains(searchQuery));
                        break;
                    case "ProductType":
                        products = products.Where(p => p.ProductType.Contains(searchQuery));
                        break;
                    case "Price":
                        if (decimal.TryParse(searchQuery, out decimal price))
                        {
                            products = products.Where(p => p.Price == price);
                        }
                        break;
                    case "CreatedAt":
                        if (DateTime.TryParse(searchQuery, out DateTime date))
                        {
                            products = products.Where(p => p.CreatedAt.Date == date.Date);
                        }
                        break;
                }
            }

            return View(products.ToList());
        }


        // Renamed Search method to avoid conflict
        public ActionResult Search(string searchProperty, string searchQuery)
        {
            return RedirectToAction("Index", new { searchProperty, searchQuery });
        }



        // GET: ProductsController/Details/5
        public ActionResult Details(int id)
        {
            var product = context.Products.Find(id); // Assuming you're using Entity Framework and have a `Products` DbSet.

            if (product == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }
        // GET: ProductsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product prod)
        {
            if (ModelState.IsValid)
            {
                prod.CreatedAt = DateTime.Now;
                //create and upload blob
                //Nuget package Azure.Storage.Blobs
                string azureBlobConnectionString = config.GetConnectionString("AzureBlobStorage");

                string jsonData = System.Text.Json.JsonSerializer.Serialize(prod);

                // Convert JSON to byte array for blob upload
                var jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonData);

                BlobServiceClient blobServiceClient = new BlobServiceClient(azureBlobConnectionString);

                //change container name
                BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient("sprint");

                // Ensure the container exists
                //containerClient.CreateIfNotExists();

                // Generate a unique blob name
                string blobName = $"product_{prod.ProductId}_{DateTime.Now}.json";

                BlobClient blobClient = containerClient.GetBlobClient(blobName);

                // Upload data to blob
                using (var stream = new MemoryStream(jsonBytes))
                {
                    blobClient.Upload(stream, overwrite: true);
                }

                //publish product object as message to service bus
                string serviceBusConnectionString = config.GetConnectionString("ServiceBusConnectionString");
                string queueName = config["SBQueueName"];
                var client = new ServiceBusClient(serviceBusConnectionString);
                ServiceBusSender sender = client.CreateSender(queueName);

                string messageBody = System.Text.Json.JsonSerializer.Serialize(prod);
                ServiceBusMessage message = new ServiceBusMessage(Encoding.UTF8.GetBytes(messageBody));

                var response = sender.SendMessageAsync(message);
                response.Wait();
                if (response.IsCompletedSuccessfully)
                {
                    TempData["Message"] = "Product added successfully";
                }
                else
                {
                    TempData["Message"] = "Product add failed";
                }
                //context.Products.Add(prod);
                //int recordsAffected = context.SaveChanges();
                //if (recordsAffected > 0)
                //{
                //    TempData["Message"] = "created successfully";
                //}
                //else
                //{
                //    TempData["Message"] = "creation failed";
                //}
                return RedirectToAction(nameof(Index));
            }
            return View(prod);
        }

        // GET: ProductsController/Edit/5
        public ActionResult Edit(int id)
        {
            var prod = context.Products.Find(id);
            return View(prod);
        }

        // POST: ProductsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Product prod)
        {
            if (ModelState.IsValid)
            {
                context.Products.Update(prod);
                int recordsAffected = context.SaveChanges();
                if (recordsAffected > 0)
                {
                    TempData["Message"] = "product updated successfully";
                }
                else
                {
                    TempData["Message"] = "Product Update failed";
                }
                return RedirectToAction(nameof(Index));
            }
            return View(prod);
        }

        // GET: ProductsController/Delete/5
        public ActionResult Delete(int id)
        {
            var prod = context.Products.Find(id);
            if (prod == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(prod);
        }

        // POST: ProductsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Product prod)
        {
            var p = context.CargoDetails.Where(p => p.ProductId == id).ToList();
            context.RemoveRange(p);
            context.SaveChanges();
            var product = context.Products.Find(id);
            context.Remove(product);
            int recordsAffected = context.SaveChanges();
            if (recordsAffected > 0)
            {
                TempData["Message"] = $"{recordsAffected} product removed successfully";
            }
            else
            {
                TempData["Message"] = "Cannot Remove Product";

            }
            return RedirectToAction(nameof(Index));
        }
        public ActionResult AddToCart(int id)
        {
            var p = context.Products.Find(id);
            //product => CartViewModel => view
            CargoViewModel model = new CargoViewModel()
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductType = p.ProductType,
                Price = p.Price,
                CreatedAt = DateTime.Now,
                Weight = p.Weight,
                Quantity = 1
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddToCart(int id, CargoViewModel vm)
        {
            //ssv
            if (ModelState.IsValid)
            {
                //check session
                List<CargoViewModel> list = new List<CargoViewModel>();
                var cartData = HttpContext.Session.GetString("cart");
                if (cartData != null)
                {
                    list = JsonConvert.DeserializeObject<List<CargoViewModel>>(cartData);
                }
                list.Add(vm);
                HttpContext.Session.SetString("cart", JsonConvert.SerializeObject(list));
                return RedirectToAction(nameof(ViewCart));
            }
            return View(vm);
        }
        public ActionResult ViewCart()
        {
            List<CargoViewModel> list = new List<CargoViewModel>();
            var cartData = HttpContext.Session.GetString("cart");
            if (cartData != null)
            {
                list = JsonConvert.DeserializeObject<List<CargoViewModel>>(cartData);
            }
            return View(list);
        }
        public ActionResult RemoveFromCart(int id)
        {
            List<CargoViewModel> list = new List<CargoViewModel>();
            var cartData = HttpContext.Session.GetString("cart");
            if (cartData != null)
            {
                list = JsonConvert.DeserializeObject<List<CargoViewModel>>(cartData);
                var cartVm = list.Find(c => c.ProductId == id);
                list.Remove(cartVm);
                HttpContext.Session.SetString("cart", JsonConvert.SerializeObject(list));
            }
            return RedirectToAction(nameof(ViewCart));
        }

    }
}
