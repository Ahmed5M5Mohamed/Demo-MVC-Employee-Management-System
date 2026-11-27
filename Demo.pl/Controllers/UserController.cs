using AutoMapper;
using Demo.DAL.Models;
using Demo.pl.Helper;
using Demo.pl.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Demo.pl.Controllers
{
	//Get , GetAll ,Add , Update , Delete
	//Index , Details ,Edit , Delete
	public class UserController : Controller
	{
		private readonly UserManager<ApplicationUsers> _userManager;
        public UserController(UserManager<ApplicationUsers> userManager)
        {
			_userManager = userManager;
        }
		public async Task<IActionResult> Index(string SearchInput)
		{
		
			var Users = Enumerable.Empty<UserViewModel>();

			if (string.IsNullOrEmpty(SearchInput))
			{
			   Users =await _userManager.Users.Select(U => new UserViewModel()
				{
					Id = U.Id,
					FirstName = U.FirstName,
					LastName = U.LastName,
					Email = U.Email,
					Roles = _userManager.GetRolesAsync(U).Result,
				}).ToListAsync();
			}
			else
			{
				Users = await _userManager.Users.Where(U => U.Email
				                  .ToLower()
								  .Contains(SearchInput.ToLower()))
					              .Select(U => new UserViewModel()
								  {
									  Id = U.Id,
									  FirstName = U.FirstName,
									  LastName = U.LastName,
									  Email = U.Email,
									  Roles = _userManager.GetRolesAsync(U).Result,
								  }).ToListAsync();
			}

			return View(Users);
		}
        public async Task<IActionResult> Details(string? id, string ViewNmae = "Details")
        {
            if (id is null)
                return BadRequest();

            
            var UserFromDB =  await _userManager.FindByIdAsync(id);

            if (UserFromDB is null)
                return NotFound();

            var user = new UserViewModel()
            {
                Id = UserFromDB.Id,
                FirstName = UserFromDB.FirstName,
                LastName = UserFromDB.LastName,
                Email = UserFromDB.Email,
                Roles = _userManager.GetRolesAsync(UserFromDB).Result
            };

            return View(ViewNmae, user);
        }

        [HttpGet]
        public Task<IActionResult> Edit(string? id)
        {
            return Details(id, "Edit");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] string id, UserViewModel model) // Server Side Validation
        {
            if (id != model.Id)
                return BadRequest();

            if(ModelState.IsValid)
            {
                var UserFromDB = await _userManager.FindByIdAsync(id);

                if (UserFromDB is null)
                    return NotFound();

                UserFromDB.FirstName = model.FirstName;
                UserFromDB.LastName = model.LastName;
                UserFromDB.Email = model.Email;

                var user = await _userManager.UpdateAsync(UserFromDB);

                return RedirectToAction(nameof(Index));                    
            }
           
            return View(model);
        }

        [HttpGet]
        public Task<IActionResult> Delete(string? id)
        {
            return Details(id, "Delete");
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] string id, UserViewModel model) // Server Side Validation
        {
            if (id != model.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var UserFromDB = await _userManager.FindByIdAsync(id);

                if (UserFromDB is null)
                    return NotFound();

                var user = await _userManager.DeleteAsync(UserFromDB);

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
    }
}
