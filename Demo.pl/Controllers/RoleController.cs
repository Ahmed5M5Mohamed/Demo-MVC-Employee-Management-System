using Demo.DAL.Models;
using Demo.pl.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Demo.pl.Controllers
{
    [Authorize (Roles = "Admin")]
    public class RoleController : Controller
    {

        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUsers> _userManager;

        public RoleController(RoleManager<IdentityRole> RoleManager , UserManager<ApplicationUsers> userManager)
        {
            _roleManager = RoleManager;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string SearchInput)
        {

            var Roles = Enumerable.Empty<RoleViewModel>();

            if (string.IsNullOrEmpty(SearchInput))
            {
                Roles = await _roleManager.Roles.Select(R => new RoleViewModel()
                {
                    Id = R.Id,
                    RoleName = R.Name,
                    
                }).ToListAsync();
            }
            else
            {
                Roles = await _roleManager.Roles.Where(R => R.Name
                                  .ToLower()
                                  .Contains(SearchInput.ToLower()))
                                  .Select(R => new RoleViewModel()
                                  {
                                      Id = R.Id,
                                      RoleName = R.Name,

                                  }).ToListAsync();
            }

            return View(Roles);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var Role = new IdentityRole()
                {
                    Name = model.RoleName,
                };
                await _roleManager.CreateAsync(Role);
                return RedirectToAction(nameof(Index));
            }
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Details(string? id, string ViewNmae = "Details")
        {
            if (id is null)
                return BadRequest();


            var RoleFromDB = await _roleManager.FindByIdAsync(id);
            if (RoleFromDB is null)
                return NotFound();

            var Role = new RoleViewModel()
            {
                Id = RoleFromDB.Id,
                RoleName = RoleFromDB.Name,
              
            };

            return View(ViewNmae, Role);
        }

        [HttpGet]
        public Task<IActionResult> Edit(string? id)
        {
            return Details(id, "Edit");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] string id, RoleViewModel model) // Server Side Validation
        {
            if (id != model.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var RoleFromDB = await _roleManager.FindByIdAsync(id);

                if (RoleFromDB is null)
                    return NotFound();

                RoleFromDB.Name = model.RoleName;
                
                

                var Role = await _roleManager.UpdateAsync(RoleFromDB);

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
        public async Task<IActionResult> Delete([FromRoute] string id, RoleViewModel model) // Server Side Validation
        {
            if (id != model.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var RoleFromDB = await _roleManager.FindByIdAsync(id);

                if (RoleFromDB is null)
                    return NotFound();

                var Role = await _roleManager.DeleteAsync(RoleFromDB);

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> AddOrRemoveUsers(string roleId)
        {
            var Role = await _roleManager.FindByIdAsync(roleId);
            if (Role is null) 
                return NotFound();

            ViewData[index: "RoleId"] = roleId;

            var UsersInRole = new List<UsersInRoleViewModel>();
            var Users = await _userManager.Users.ToListAsync();

            foreach (var user in Users)
            {
                var userInRole = new UsersInRoleViewModel()
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                };
                if(await _userManager.IsInRoleAsync(user,Role.Name))
                {
                    userInRole.IsSelected = true;
                }
                else
                {
                    userInRole.IsSelected= false;
                }
               
                UsersInRole.Add(userInRole);
            }

            return View(UsersInRole);

        }

        [HttpPost]
        public async Task<IActionResult> AddOrRemoveUsers(string roleId,List<UsersInRoleViewModel> users)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role is null)
                return NotFound();

            if(ModelState.IsValid)
            {
                foreach (var user in users)
                {
                    var AppUser =await _userManager.FindByIdAsync(user.UserId);
                    if (AppUser is not null)
                    {
                        if (user.IsSelected && !await _userManager.IsInRoleAsync(AppUser, role.Name))
                        {
                            await _userManager.AddToRoleAsync(AppUser, role.Name);
                        }
                        else if (!user.IsSelected && await _userManager.IsInRoleAsync(AppUser, role.Name))
                        {
                            await _userManager.RemoveFromRoleAsync(AppUser, role.Name);
                        }
                    }

                }
                return RedirectToAction(nameof(Edit),new { id = roleId});
            }

            return View(users);

        }
    }
}
