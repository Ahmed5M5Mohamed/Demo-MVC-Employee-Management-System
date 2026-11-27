using Demo.pl.Models;
using Demo.pl.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace Demo.pl.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IScopedServices scoped1;
        private readonly IScopedServices scoped2;
        private readonly ITransientServices transient1;
        private readonly ITransientServices transient2;
        private readonly ISingletonServices singleton1;
        private readonly ISingletonServices singleton2;

        public HomeController(ILogger<HomeController> logger,
                              IScopedServices scoped1,
                              IScopedServices scoped2,
                              ITransientServices transient1,
                              ITransientServices transient2,
                              ISingletonServices singleton1,
                              ISingletonServices singleton2)         // Ask CLR Create Object
        {
            _logger = logger;
            this.scoped1 = scoped1;
            this.scoped2 = scoped2;
            this.transient1 = transient1;
            this.transient2 = transient2;
            this.singleton1 = singleton1;
            this.singleton2 = singleton2;
        }

        public IActionResult Index()
        {
            return View();
        }

        public string TestLifeTime()
        {
            StringBuilder builder = new StringBuilder();

            builder.Append($"scoped01 :: {scoped1.GetGuid()}\n");
            builder.Append($"scoped02 :: {scoped2.GetGuid()}\n\n");
            builder.Append($"transient01 :: {transient1.GetGuid()}\n");
            builder.Append($"transient02 :: {transient2.GetGuid()}\n\n");
            builder.Append($"singleton01 :: {singleton1.GetGuid()}\n");
            builder.Append($"singleton02 :: {singleton2.GetGuid()}\n");   
            
            return builder.ToString();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
