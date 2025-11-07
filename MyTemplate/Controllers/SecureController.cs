// using Microsoft.AspNetCore.Authorization;

// namespace MyTemplate.Controllers
// {
//     [Authorize] // This protects the entire controller
//     public class SecureController : Controller
//     {
//         public IActionResult Index()
//         {
//             var username = User.Identity.Name;
//             return View();
//         }

//         [AllowAnonymous] // This allows anonymous access to specific action
//         public IActionResult Public()
//         {
//             return View();
//         }
//     }
// }
