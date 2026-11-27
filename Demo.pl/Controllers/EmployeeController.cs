using AutoMapper;
using Demo.DAL.Models;
using Demo.pl.Helper;
using Demo.pl.ViewModels;
using Drmo.BLL.Interfaces;
using Drmo.BLL.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Demo.pl.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        //private EmployeeRepository _employeeRepository; // Null
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper mapper;

        //private DepartmentRepository _departmentRepository;
        public EmployeeController( IUnitOfWork unitOfWork  /*EmployeeRepository employeeRepository*/,IMapper mapper)//,DepartmentRepository departmentRepository) //Ask CLR Create Object From DepartmentRepository
        {
            //_employeeRepository = employeeRepository;
             _unitOfWork = unitOfWork;
            this.mapper = mapper;
            //_departmentRepository = departmentRepository;
        }

        // Get All
        public async Task<IActionResult> Index(string SearchInput)
        {
            //var Employees = _employeeRepository.GetAll();

            var Employees = Enumerable.Empty<Employee>();

            if (string.IsNullOrEmpty(SearchInput))
            {
                //Employees = _employeeRepository.GetAll(); // return IEnumerable<Employee> 
                Employees = await  _unitOfWork.EmployeeRepository.GetAll();
            }
            else
            {
                //Employees = _employeeRepository.GetbyName(SearchInput.ToLower());
                Employees = await _unitOfWork.EmployeeRepository.GetbyName(SearchInput);
            }

            var Result = mapper.Map<IEnumerable<EmployeeViewModel>>(Employees);

            return View(Result);

            // View's Dictionary: Transfer Exstra Informations

            // 1. ViewData -> Property Inherited From Class Controller : Dictionary

            ViewData["Message"] = "Hello ViewData";

            // 2. ViewBag -> Property Inherited From Class Controller : Dynamic

            ViewBag.Message = "Hello ViewBag";

           // 3. TempData -> Transfer Information From Request To Another

            return View(Employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            //ViewData["Departments"] = _departmentRepository.GetAll();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeViewModel model)
        {
            if (ModelState.IsValid) // Server Side Validation
            {
                model.ImageName = DocumentSettings.UploadFile(model.Image, "Images");

                var Employee = mapper.Map<Employee>(model);
                //Employee employee = new Employee()
                //{
                //    Id = model.Id,
                //    Name = model.Name,
                //    HireDate = model.HireDate,
                //    Salary = model.Salary,
                //    Address = model.Address,
                //    Phone = model.Phone,
                //    DateOfCreation = model.DateOfCreation,
                //    DepartmentId = model.DepartmentId,
                //    Department = model.Department,
                //    IsActive = model.IsActive,
                //};
                //int count = _employeeRepository.Add(model);
                _unitOfWork.EmployeeRepository.Add(Employee);
                int count = await _unitOfWork.Complete();
                if (count > 0)
                {
                    TempData["Message"] = "Employee Added!";

                   
                }
                else
                {
                    TempData["Message"] = "Employee Does not Added!";
                }
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        public async Task<IActionResult> Details(int? id, string ViewNmae = "Details")
        {
            if (id is null)
                return BadRequest();

            //var Employees = _employeeRepository.Get(id.Value);
            var Employees = await _unitOfWork.EmployeeRepository.Get(id.Value);

            var Result = mapper.Map<EmployeeViewModel>(Employees);

            if (Employees is null)
                return NotFound();

            return View(ViewNmae, Result);
        }

        [HttpGet]
        public Task<IActionResult> Edit(int? id)
        {
            //ViewData["Departments"] = _departmentRepository.GetAll();

            return Details(id, "Edit");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, EmployeeViewModel model) // Server Side Validation
        {
            if (id != model.Id)
                return BadRequest();


            if (model.ImageName is not null)
            {
                DocumentSettings.DeleteFile(model.ImageName, "Images");
               
            }
            model.ImageName = DocumentSettings.UploadFile(model.Image, "Images");

            var Result = mapper.Map<Employee>(model);

            //var count = _employeeRepository.Update(model);

            _unitOfWork.EmployeeRepository.Update(Result);
                var count = await _unitOfWork.Complete();
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            
            

            return View(Result);
        }

        [HttpGet]
        public Task<IActionResult> Delete(int? id)
        {
            return Details(id, "Delete");
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] int? id, EmployeeViewModel model) // Server Side Validation
        {
            if (id != model.Id)
                return BadRequest();

            var result = mapper.Map<Employee>(model);

            
            //var count = _employeeRepository.Delete(model);

             _unitOfWork.EmployeeRepository.Delete(result);
             var count = await _unitOfWork.Complete();

            if (count > 0)
            {
                DocumentSettings.DeleteFile(model.ImageName, "Images");

                return RedirectToAction(nameof(Index));
            }
            

            return View(model);
        }
    }
}
