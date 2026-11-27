using Microsoft.AspNetCore.Mvc;
using Drmo.BLL.Interfaces;
using Drmo.BLL.Repositories;
using Demo.DAL.Models;
using Demo.pl.ViewModels;
using System.Collections.Generic;
using AutoMapper;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
namespace Demo.pl.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly IMapper mapper;
        private readonly IUnitOfWork _UnitOfWork;

        //private DepartmentRepository _departmentRepository; // Null

        public DepartmentController( IUnitOfWork unitOfWork /*DepartmentRepository departmentRepository*/,IMapper mapper) //Ask CLR Create Object From DepartmentRepository
        {
            //_departmentRepository = departmentRepository;
            _UnitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        // Get All
        public async Task<IActionResult> Index()
        {
            //var Departments = _departmentRepository.GetAll();
            var Departments = await _UnitOfWork.DepartmentRepository.GetAll();
            var Result = mapper.Map<IEnumerable<DepartmentViewModel>>(Departments);

            return View(Result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(DepartmentViewModel model)
        {
            var Departments = mapper.Map<Department>(model);
            if (ModelState.IsValid) // Server Side Validation
            {
                //int count = _departmentRepository.Add(model);
                _UnitOfWork.DepartmentRepository.Add(Departments);
                int count = await _UnitOfWork.Complete();
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(model);
        }

        public async Task<IActionResult> Details(int? id, string ViewNmae = "Details")
        {
            if (id is null)
                return BadRequest();


            //var department = _departmentRepository.Get(id.Value);
            var department = await _UnitOfWork.DepartmentRepository.Get(id.Value);
            if (department is null)
                return NotFound();

            var Result = mapper.Map<DepartmentViewModel>(department);


            return View(ViewNmae, Result);
        }

        [HttpGet]
        public Task<IActionResult> Edit(int? id)
        {
            return Details(id, "Edit");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int? id ,Department model) // Server Side Validation
        {
            if (id != model.Id)
                return BadRequest();
            
            if (ModelState.IsValid) 
            {
                //var count = _departmentRepository.Update(model);
                _UnitOfWork.DepartmentRepository.Update(model);
                var count = await _UnitOfWork.Complete();
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            var Result = mapper.Map<DepartmentViewModel>(model);

            return View(Result);
        }

        [HttpGet]
        public Task<IActionResult> Delete(int? id)
        {
            return Details(id, "Delete");
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] int? id, Department model) // Server Side Validation
        {
            //if (id != model.Id)
            //    return BadRequest();

            if (ModelState.IsValid)
            {
                //var count = _departmentRepository.Delete(model);
                _UnitOfWork.DepartmentRepository.Delete(model);
                var count = await _UnitOfWork.Complete();
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            var Result = mapper.Map<DepartmentViewModel>(model);

            return View(Result);
        }
    }
}
