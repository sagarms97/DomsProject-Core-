using DMS.DataAccess.Repository.IRepository;
using DMS.Models;
using DMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DomsProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OutwardMasterController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDropdownService _dropdownService;

        public OutwardMasterController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, IDropdownService dropdownService)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _dropdownService = dropdownService;
        }
        public IActionResult AddOutward(int? id)
        {
            OutwardMasterVM vm = new()
            {
                // the names DepartmentList,OutwardMaster are taken from OutwardMasterVM
                DepartmentList = _dropdownService.GetDepartments(),
                YearList = _dropdownService.GetAcademicYears(),
                OutwardMaster = new OutwardMaster()
            };
            if (id == null || id == 0)
            {
                return View(vm);
            }
            else
            {
                vm.OutwardMaster = _unitOfWork.OutwardMaster.Get(u => u.OutwardID == id,tracked: false);
                return View(vm);
            }
        }

        [HttpPost]
        public IActionResult AddOutward(OutwardMasterVM vm)
        {
            if (ModelState.IsValid)
            {
                bool exist = _unitOfWork.OutwardMaster.GetAll()
                    .Any(u => u.OutwardNo == vm.OutwardMaster.OutwardNo && u.OutwardID != vm.OutwardMaster.OutwardID);
                if (exist)
                {
                    ModelState.AddModelError("OutwardMaster.OutwardNo", "This OutwardNo Number is already added.");
                    vm.DepartmentList = _dropdownService.GetDepartments();
                    vm.YearList = _dropdownService.GetAcademicYears();
                    return View(vm);
                }
                else
                {

                    if (vm.OutwardMaster.OutwardID == 0)
                    {
                        vm.OutwardMaster.CreatedDate = DateTime.Now;
                        vm.OutwardMaster.UpdatedDate = DateTime.Now;
                        _unitOfWork.OutwardMaster.Add(vm.OutwardMaster);
                        TempData["success"] = "Outward Added Successfully";
                    }
                    else
                    {
                        vm.OutwardMaster.UpdatedDate = DateTime.Now;
                        _unitOfWork.OutwardMaster.update(vm.OutwardMaster);
                        TempData["success"] = "Outward updated Successfully";
                    }
                    _unitOfWork.Save();
                    return RedirectToAction("OutwardList");
                }
              
            }
          
                return View(vm);
        }

        public IActionResult OutwardList()
        {
            OutwardMasterVM vm = new OutwardMasterVM()
            {
                outwardMasterList = _unitOfWork.OutwardMaster.GetAll(includeProperties:"DepartmentMaster").ToList()
            };
            return View();
        }

        #region API Calls
        [HttpGet]
        public IActionResult GetAll()
        {
            List<OutwardMaster> objList = _unitOfWork.OutwardMaster.GetAll(includeProperties: "DepartmentMaster").ToList();
            return Json(new
            {
                data = objList
            });
        }

        [HttpPost]
        public IActionResult Delete(int? id)
        {
            var DeleteOutward = _unitOfWork.OutwardMaster.Get(u => u.OutwardID ==  id);
            if(DeleteOutward == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Error while deleting"
                });
            }
            else
            {
                _unitOfWork.OutwardMaster.Remove(DeleteOutward);
                _unitOfWork.Save();
                return Json(new
                {
                    success = true,
                    message = "Delete Successful"
                });
            }
        }
        #endregion
    }
}
