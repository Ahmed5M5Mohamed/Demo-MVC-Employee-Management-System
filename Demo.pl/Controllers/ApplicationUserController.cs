using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.pl.Controllers
{
	
	public class ApplicationUserController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
