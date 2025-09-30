using DataAccessLayer.Concrete;
using EntitiyLayer.Concrete;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LibraryApp.Controllers
{
    public class LoginController : Controller
    {
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task <IActionResult> Index(Writers p)
        {
            Context c = new Context();
            var value = c.Writerses.FirstOrDefault(x => x.EMail == p.EMail &&
            x.Password == p.Password);
            if(value!= null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, p.EMail)
                };
                var useridentity = new ClaimsIdentity(claims, "a");
                ClaimsPrincipal principal = new ClaimsPrincipal(useridentity);
                await HttpContext.SignInAsync(principal);
                if (p.EMail == "admin@gmail.com" && p.Password== "ab2345")
                {
                    return RedirectToAction("Index", "Admin"); // Admin sayfasına yönlendirme
                }
                else
                {
                    return RedirectToAction("Index", "Default"); // Kullanıcı ana sayfasına yönlendirme
                }
            }
            
            else
            {
                return View();
            }
            

        }
    }
}
