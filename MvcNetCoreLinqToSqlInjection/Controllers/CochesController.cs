using Microsoft.AspNetCore.Mvc;
using MvcNetCoreLinqToSqlInjection.Models;
using System.Runtime.CompilerServices;

namespace MvcNetCoreLinqToSqlInjection.Controllers
{
    public class CochesController : Controller
    {
        private ICoche car;
        public CochesController(ICoche car)
        {
            this.car = car;
        }

        public IActionResult Index()
        {
                
            return View(this.car);
        }

        [HttpPost]
        public IActionResult Index(string accion)
        {
            if(accion == "acelerar")
            {
                this.car.Acelerar();
            } else
            {
                this.car.Frenar();
            }
            return View(this.car);
        }
    }
}
