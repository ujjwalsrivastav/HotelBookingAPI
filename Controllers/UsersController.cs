// using HotelBookingAPI.Data;
// using HotelBookingAPI.Models;
// using Microsoft.AspNetCore.Mvc;
// using MongoDB.Driver;

// namespace HotelBookingAPI.Controllers
// {
//     public class UsersController : Controller
//     {
//         private readonly MongoDbContext _context;

//         public UsersController(MongoDbContext context)
//         {
//             _context = context;
//         }

//         // Register
//         public IActionResult Register() => View();

//         [HttpPost]
//         public IActionResult Register(string username, string password, string role)
//         {
//             if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
//             {
//                 ViewBag.Error = "All fields are required";
//                 return View();
//             }

//             var existing = _context.Users.Find(u => u.Username == username).FirstOrDefault();
//             if (existing != null)
//             {
//                 ViewBag.Error = "Username already exists";
//                 return View();
//             }

//             _context.Users.InsertOne(new User
//             {
//                 Username = username,
//                 Password = password,
//                 Role = Enum.Parse<UserRole>(role)
//             });

//             return RedirectToAction("Login");
//         }

//         // Login
//         public IActionResult Login() => View();

//         [HttpPost]
//         public IActionResult Login(string username, string password)
//         {
//             var user = _context.Users.Find(u => u.Username == username && u.Password == password).FirstOrDefault();
//             if (user == null)
//             {
//                 ViewBag.Error = "Invalid credentials";
//                 return View();
//             }

//             HttpContext.Session.SetString("Username", user.Username);
//             HttpContext.Session.SetString("UserId", user.Id!);
//             HttpContext.Session.SetString("Role", user.Role.ToString());
            

//             return RedirectToAction("Index", "Home");
//         }

//         // Logout
//         public IActionResult Logout()
//         {
//             HttpContext.Session.Clear();
//             return RedirectToAction("Index", "Home");
//         }
//     }
// }
