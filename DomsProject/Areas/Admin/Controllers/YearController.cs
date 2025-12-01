using DMS.DataAccess.Repository;
using DMS.DataAccess.Repository.IRepository;
using DMS.Models;
using DMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DomsProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class YearController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public YearController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult AddYear(int? id)
        {
            //---before ---- viewModel ------
            //List<Year> ListAcademicYears = _unitOfWork.AcademicYear.GetAll().ToList();
            //return View(ListAcademicYears);


            //---after ---- viewModel ------
            //var viewModel = new AcademicYearVM
            //{
            //    YearList = _unitOfWork.AcademicYear.GetAll().ToList()  // after adding ViewModel
            //};
            //return View(viewModel);

            // ------For edit button ----
            AcademicYearVM vm = new AcademicYearVM();
            if (id == null || id==0)
            {
                vm.Year = new Year();
            }
            else
            {
                vm.Year= _unitOfWork.AcademicYear.Get(u => u.Id==id);
            }
            vm.YearList= _unitOfWork.AcademicYear.GetAll().OrderByDescending(u => u.Id).ToList();
            return View(vm);
        }

        //[HttpPost]                      //---before ---- viewModel ------
        //public IActionResult AddYear(Year obj)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _unitOfWork.AcademicYear.Add(obj);
        //        _unitOfWork.Save();
        //        TempData["Success"] = "AcademicYear Created Successfully";
        //        return RedirectToAction("AddYear"); // Avoid resubmission
        //    }
        //    return View(obj);
        //}

        [HttpPost]                           //---After ---- viewModel ------
        public IActionResult AddYear(AcademicYearVM obj)
        {
            if (ModelState.IsValid)
            {
                if (obj.Year.Id == 0)
                {
                    _unitOfWork.AcademicYear.Add(obj.Year);
                    TempData["Success"] = "AcademicYear Created Successfully";
                }
                else
                {
                    _unitOfWork.AcademicYear.update(obj.Year);
                    TempData["Success"] = "AcademicYear Updated Successfully";
                }
                _unitOfWork.Save();
                return RedirectToAction("AddYear", new { id = 0 }); // just because of using add + Edit + list options in same page
            }
            // reload list if invalid
         
            obj.YearList = _unitOfWork.AcademicYear.GetAll().OrderByDescending(u => u.Id).ToList();
            return View(obj);
        }

        [HttpPost]
        public IActionResult Delete (int? id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            
            var AcademicId = _unitOfWork.AcademicYear.Get(u => u.Id == id);
            if(AcademicId == null)
            {
                return NotFound();
            }
            _unitOfWork.AcademicYear.Remove(AcademicId);
            _unitOfWork.Save();
            TempData["success"] = " Year Deleted SuccessFully";
            return RedirectToAction("AddYear");
        }

    }
}
