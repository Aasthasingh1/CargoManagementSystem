using CMSproject1.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CMSproject1.Controllers
{
    public class UsersController : Controller
    {
        //private readonly UserManager<IdentityUser> _userService;
        //private readonly RoleManager<IdentityRole> _roleManager;

        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        // GET: UsersController
        public async Task<IActionResult> Index(string roleFilter = "All")
        {
            var users = new List<UserViewModel>();

            foreach (var user in _userManager.Users.ToList())
            {
                var roles = await _userManager.GetRolesAsync(user);

                // Check role filters
                if (roleFilter == "Employee" && roles.Contains("Employee"))
                {
                    users.Add(new UserViewModel
                    {
                        Id = user.Id,
                        Email = user.Email,
                        //Phone = user.PhoneNumber,
                        Role = "Employee"
                    });
                }
                else if (roleFilter == "Customer" && roles.Contains("Customer"))
                {
                    users.Add(new UserViewModel
                    {
                        Id = user.Id,
                        Email = user.Email,
                        //Phone = user.PhoneNumber,
                        Role = "Customer"
                    });
                }
                else if (roleFilter == "Admin" && roles.Contains("Admin"))
                {
                    users.Add(new UserViewModel
                    {
                        Id = user.Id,
                        Email = user.Email,
                       // Phone = user.PhoneNumber,
                        Role = "Admin"
                    });
                }
                else if (roleFilter == "All")
                {
                    // Determine the role dynamically
                    string role = roles.Contains("Admin") ? "Admin" :
                                  roles.Contains("Employee") ? "Employee" :
                                  roles.Contains("Customer") ? "Customer" :
                                  "Unknown";

                    users.Add(new UserViewModel
                    {
                        Id = user.Id,
                        Email = user.Email,
                       // Phone = user.PhoneNumber,
                        Role = role
                    });
                }
            }

            ViewBag.SelectedRole = roleFilter; // ✅ Set ViewBag for dropdown selection in the View

            return View(users);
        }

        //var model = new UserViewModel
        //{
        //    Employees = employeeUsers,
        //    Customers = customerUsers
        //};


        // GET: UsersController/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        public async Task<IActionResult> Details(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound(); // Return 404 if user not found
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.Contains("Employee") ? "Employee" :
                       "Unknown"; // Determine role dynamically

            var model = new UserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                //Phone = user.PhoneNumber,
                Role = role
            };

            return View(model); // Pass model to the view
        }

        // GET: UsersController/Create
        public ActionResult Create()
        {
            return View();
        }
        
        // POST: UsersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            //if (model.Phone == "")
            //{
            //    model.Phone = "0000000000";
            //}
            if (ModelState.IsValid)
            {
                // Ensure the "Employee" role exists
                if (!await _roleManager.RoleExistsAsync("Employee"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Employee"));
                }

                // Create new IdentityUser
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    //PhoneNumber = model.Phone
                };

                // Set a default password or modify to accept a password
                var result = await _userManager.CreateAsync(user, "Default@123");

                if (result.Succeeded)
                {
                    // Assign the "Employee" role
                    await _userManager.AddToRoleAsync(user, "Employee");

                    return RedirectToAction("Index"); // Redirect to users list
                }

                // Display errors if creation fails
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }

        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                //Phone = user.PhoneNumber,
                Role = "Employee" // Role is fixed
            };

            return View(model);
        }

        // POST: Users/Edit/{id}
        [HttpPost]
        public async Task<IActionResult> Edit(UserViewModel model)
        {
            //if (string.IsNullOrEmpty(model.Phone))
            //{
            //    model.Phone = "0000000000";
            //}

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                {
                    ModelState.AddModelError("", "User not found.");
                    return View(model);
                }

                // ❌ Removed role modification logic since the role is always "Employee"

                //user.PhoneNumber = model.Phone;
                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    ModelState.AddModelError("", "Error updating user details.");
                    return View(model);
                }

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        /*
        // POST: Users/Edit/{id}
        [HttpPost]
        public async Task<IActionResult> Edit(UserViewModel model)
        {
            if (model.Phone == "")
            {
                model.Phone = "0000000000";
            }
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                {
                    ModelState.AddModelError("", "User not found.");
                    return View(model);
                }

                var existingRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, existingRoles);

                var employeeRole = await _roleManager.FindByNameAsync("Employee");
                if (employeeRole == null)
                {
                    employeeRole = new IdentityRole("Employee");
                    await _roleManager.CreateAsync(employeeRole);
                }

                await _userManager.AddToRoleAsync(user, "Employee");

                user.PhoneNumber = model.Phone;
                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    ModelState.AddModelError("", "Error updating user details.");
                    return View(model);
                }

                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        */
        //[HttpPost]
        //public async Task<IActionResult> Edit(UserViewModel model)
        //{
        //    if (model.Phone == "")
        //    {
        //        model.Phone = "0000000000";
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        var user = await _userManager.FindByIdAsync(model.Id);
        //        if (user == null)
        //        {
        //            ModelState.AddModelError("", "User not found.");
        //            return View(model);
        //        }

        //        var existingRoles = await _userManager.GetRolesAsync(user);
        //        await _userManager.RemoveFromRolesAsync(user, existingRoles);

        //        var employeeRole = await _roleManager.FindByNameAsync("Employee");
        //        if (employeeRole == null)
        //        {
        //            employeeRole = new IdentityRole("Employee");
        //            await _roleManager.CreateAsync(employeeRole);
        //        }

        //        await _userManager.AddToRoleAsync(user, "Employee");

        //        user.PhoneNumber = model.Phone;
        //        var updateResult = await _userManager.UpdateAsync(user);

        //        if (!updateResult.Succeeded)
        //        {
        //            var errorMessages = updateResult.Errors.Select(e => e.Description);
        //            Console.WriteLine("Update Errors: " + string.Join(", ", errorMessages));

        //            ModelState.AddModelError("", "Error updating user details.");
        //            return View(model);
        //        }

        //        Console.WriteLine("Redirecting to Index..."); // Debugging log
        //        return RedirectToAction(nameof(Index));
        //    }

        //    // If ModelState is invalid, log errors
        //    var errors = ModelState.Values.SelectMany(v => v.Errors)
        //                                  .Select(e => e.ErrorMessage);
        //    Console.WriteLine("ModelState Errors: " + string.Join(", ", errors));

        //    return View(model);
        //}

        // GET: UsersController/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound(); // Return 404 if user not found
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.Contains("Employee") ? "Employee" :
                       "Unknown";

            var model = new UserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                //Phone = user.PhoneNumber,
                Role = role
            };

            return View(model); // Show user details before deletion
        }


        // POST: UsersController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Error deleting user.");
                return View();
            }

            return RedirectToAction(nameof(Index)); // Redirect back to the user list
        }


        /*
            // GET: UsersController
        public ActionResult Index()
        {
            return View();
        }

        // GET: UsersController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UsersController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: UsersController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: UsersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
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

        // GET: UsersController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UsersController/Delete/5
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
        } */
    }
}

