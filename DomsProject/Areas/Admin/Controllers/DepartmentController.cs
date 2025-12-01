using DMS.DataAccess.Data;
using DMS.DataAccess.Repository;
using DMS.DataAccess.Repository.IRepository;
using DMS.Models;
using DMS.Models.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Policy;

namespace DomsProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DepartmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult DeptList()
        {
            List<DepartmentMaster> ObjList = _unitOfWork.DepartmentMaster.GetAll().ToList();
            return View(ObjList);
        }

        public IActionResult AddDepartment(int? id)
        {
            DepartmentMasterVM vm = new()
            {
                YearList = _unitOfWork.AcademicYear.GetAll().Select(u => new SelectListItem
                {
                    Text = u.AcademicYear,
                    Value = u.AcademicYear
                    // Value = u.Id.ToString()
                }),
                DepartmentMaster = new DepartmentMaster()
            };

            if (id == null || id == 0)
            {
                return View(vm);
            }
            else
            {
                vm.DepartmentMaster = _unitOfWork.DepartmentMaster.Get(u => u.DepartmentID == id, tracked: false);
                return View(vm);
            }


        }

        [HttpPost]
        public IActionResult AddDepartment(DepartmentMasterVM obj)
        {
            if (ModelState.IsValid)
            {
                if (obj.DepartmentMaster.DepartmentID == 0)
                {
                    obj.DepartmentMaster.CreatedDate = DateTime.Now;
                    obj.DepartmentMaster.UpdatedDate = DateTime.Now;
                    _unitOfWork.DepartmentMaster.Add(obj.DepartmentMaster);
                    TempData["success"] = "Department Created SuccessFully";
                }
                else
                {
                    var fromdb = _unitOfWork.DepartmentMaster.Get(u => u.DepartmentID == obj.DepartmentMaster.DepartmentID);

                    if (fromdb == null)
                        return NotFound();

                    // Keep old CreatedDate
                    obj.DepartmentMaster.CreatedDate = fromdb.CreatedDate;

                    // Always update UpdatedDate
                    obj.DepartmentMaster.UpdatedDate = DateTime.Now;

                    _unitOfWork.DepartmentMaster.update(obj.DepartmentMaster);
                    TempData["success"] = "Department Updates SuccessFully";
                }
                _unitOfWork.Save();
                return RedirectToAction("DeptList");
            }
            else
            {
                obj.YearList = _unitOfWork.AcademicYear.GetAll().Select(u => new SelectListItem
                {
                    Text = u.AcademicYear,
                    Value = u.AcademicYear
                });
                return View(obj);
            }

        }

        #region API Calls
        [HttpGet]

        public IActionResult GetAll()
        {
            List<DepartmentMaster> objDepartmentList = _unitOfWork.DepartmentMaster.GetAll().ToList();
            return Json(new
            {
                data = objDepartmentList
            });
        }

        [HttpDelete]
        public IActionResult Delete(int? id)           // Here we deleting Product so we dont need Delete page and Its logic
        {
            var departmentToBeDeleted = _unitOfWork.DepartmentMaster.Get(u => u.DepartmentID == id);
            if (departmentToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            //var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath,
            //    productToBeDeleted.ImageUrl.TrimStart('\\'));

            //if (System.IO.File.Exists(oldImagePath))
            //{
            //    System.IO.File.Delete(oldImagePath);
            //}
            _unitOfWork.DepartmentMaster.Remove(departmentToBeDeleted);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Delete Successful" });
            // now we need alert for deleting . so using sweetaleert 
        }

        #endregion

    }
}
