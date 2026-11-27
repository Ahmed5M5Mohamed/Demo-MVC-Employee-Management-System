using Demo.DAL.Models;
using Demo.pl.Helper;
using Demo.pl.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Demo.pl.Controllers
{
	
    public class AccountController : Controller
    {
		private readonly UserManager<ApplicationUsers> _userManager;
		private readonly SignInManager<ApplicationUsers> _signInManager;

		public AccountController(UserManager<ApplicationUsers> userManager, SignInManager<ApplicationUsers> signInManager)
        {
			_userManager = userManager;
			_signInManager = signInManager;
		}



		#region Sign Up

		[HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

		[HttpPost]
		public async Task<IActionResult> SignUp(SignUpViewModel model)
		{
			if(ModelState.IsValid) //Server Side Validation
			{
			    var User =await _userManager.FindByNameAsync(model.UserName);
				if(User is null)
				{
					User = await _userManager.FindByEmailAsync(model.Email);
					if(User is null)
					{
						//Manual Mapping
						User = new ApplicationUsers()
						{
							UserName = model.UserName,
							Email = model.Email,
							FirstName = model.FirstName,
							LastName = model.LastName,
							IsAgree	= model.IsAgree	
						};
						
					}

					var Result = await _userManager.CreateAsync(User, model.Password);
					if(Result.Succeeded)
						return RedirectToAction(nameof(SignIn));
					
					foreach(var error in Result.Errors)
					{
						ModelState.AddModelError(string.Empty, error.Description);
					}
					
				}
				ModelState.AddModelError(string.Empty, errorMessage : "User Is Already Exits (:");
			}
			
			return View(model);
		}

		#endregion


		#region Sign In
		[HttpGet]
		public IActionResult SignIn()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> SignIn(SignInViewModel model)
		{

			if(ModelState.IsValid)
			{
				var User =await _userManager.FindByEmailAsync(model.Email);
				if(User is not null)
				{
					var Flag = await _userManager.CheckPasswordAsync(User,model.Password);
					if(Flag)
					{
					    var Result = await _signInManager.PasswordSignInAsync(User ,model.Password , model.RememberMe,false);
						if(Result.Succeeded)
						{
							return RedirectToAction(nameof(HomeController.Index),controllerName:"Home");
						}

					}

				}
				ModelState.AddModelError(string.Empty, errorMessage: "Invalid Login!!");
			}

			return View(model);
		}



		#endregion


		#region Sign Out

		public new async Task<IActionResult> SignOut()
		{
			await _signInManager.SignOutAsync();
			return RedirectToAction(nameof(SignIn));
		}
		#endregion


		#region Forget Password

		public IActionResult ForgetPassword()
		{
			return View();
		}

		public async Task<IActionResult>  SendResetPasswordUrl(ForgetPasswordViewModel model)
		{
			if(ModelState.IsValid)
			{
			    var User =await _userManager.FindByEmailAsync(model.Email);
				if(User is not null)
				{
					var token = await _userManager.GeneratePasswordResetTokenAsync(User);
					var url = Url.Action(action: "ResetPassword", "Account", new {email = model.Email,token = token},Request.Scheme);


					//https://localhost:44346/Account/ResetPassword?email=ahmed@gmail.com&token=

					var email = new Email()
					{
						Subject = "Reset Your Password",
						Recipients = model.Email,
						body = url,
					};
					Emailsettings.SendEmail(email);

					return RedirectToAction(nameof(CheackYourInbox));
				}
				ModelState.AddModelError(string.Empty, errorMessage: "Invalid Email");
			}
			return View(model);
		}



		public IActionResult CheackYourInbox()
		{
			return View();
		}

		#endregion


		#region Reset Password 
		[HttpGet]
		public IActionResult ResetPassword(string email , string token)
		{
			TempData[key: "email"] = email;
			TempData[key: "token"] = token;
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
		{
			if (ModelState.IsValid)
			{
				var email = TempData[key: "email"] as string;
				var token = TempData[key: "token"] as string;

				var User = await _userManager.FindByEmailAsync(email);
				if (User is not null)
				{
					var result = await _userManager.ResetPasswordAsync(User, token, model.NewPassword);
					if (result.Succeeded)
						return RedirectToAction(nameof(SignIn));

					foreach (var error in result.Errors)
					{
						ModelState.AddModelError(string.Empty, error.Description);
					}
				}
				ModelState.AddModelError(string.Empty, errorMessage: "Invalid Reset Password!! ");
			}
			
			return View(model);
		}

		#endregion


		public IActionResult AccessDenied()
		{
			return View();
		}





	}
}
