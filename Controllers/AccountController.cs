using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TenxProject.Models;

namespace TenxProject.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }
        
        
        [HttpPost]
       public ActionResult Login(Account acc)
        
        {
            if (ModelState.IsValid)
            {
                if (acc.UserName == "admin" && acc.Password == "123")

                {
                    return RedirectToAction("Create", "Purchase");
                }
            }
            return View(acc);
        }
        public ActionResult Home()
        {
            return View();
        }
    }
}