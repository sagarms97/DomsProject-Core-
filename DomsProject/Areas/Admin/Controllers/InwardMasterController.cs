using DMS.DataAccess.Repository.IRepository;
using DMS.Models;
using DMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DomsProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class InwardMasterController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDropdownService _dropdownService;

        public InwardMasterController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, IDropdownService dropdownService)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _dropdownService = dropdownService;
        }
        public IActionResult AddInward(int? id)
        {
            var InwardMaster = new InwardMaster();
            if (id == null || id == 0)
            {
                return View(InwardMaster);
            }
            else
            {
                InwardMaster = _unitOfWork.InwardMaster.Get(u => u.InwardID == id);
                return View(InwardMaster);
            }

        }

        [HttpPost]
        public IActionResult AddInward(InwardMaster obj, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                bool exist = _unitOfWork.InwardMaster.GetAll()
                    .Any(u => u.InwardNo == obj.InwardNo && u.InwardID != obj.InwardID);

                if (exist)
                {
                    ModelState.AddModelError("InwardNo", "This Inward Number is already added.");
                    return View(obj);
                }
                else
                {

                    string wwwRootPath = _webHostEnvironment.WebRootPath;  //we got the root path
                    if (file != null)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);   //RandomName + Extension
                        string InwardPhotoPath = Path.Combine(wwwRootPath, @"Images\Inwards");     //Location

                        //when imageurl is empty there may be not initialised in any input file
                        if (!string.IsNullOrEmpty(obj.FilePath))
                        {
                            //Delete old image
                            var oldImagePath = Path.Combine(wwwRootPath, obj.FilePath.TrimStart('\\'));

                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }

                        //Let save the image
                        using (var fileStream = new FileStream(Path.Combine(InwardPhotoPath, fileName), FileMode.Create))
                        {
                            file.CopyTo(fileStream);
                        }

                        obj.FilePath = @"\Images\Inwards\" + fileName;
                    }
                    if (obj.InwardID == 0)
                    {
                        obj.CreatedBy = "Admin";
                        obj.CreatedDate = DateTime.Now;
                        obj.UpdatedDate = DateTime.Now;

                        _unitOfWork.InwardMaster.Add(obj);
                        TempData["success"] = "Inward Document Added";
                    }
                    else
                    {
                        obj.UpdatedDate = DateTime.Now;
                        _unitOfWork.InwardMaster.update(obj);
                        TempData["success"] = "Inward Document Updated";
                    }
                    _unitOfWork.Save();
                    return RedirectToAction("InwardList");
                }
            }
            return View(obj);
        }

        public IActionResult InwardList()
        {
            // List<InwardMaster> objInwards = _unitOfWork.InwardMaster.GetAll().ToList();
            // return View(objInwards);
            // because we called api
            return View();
        }

        public IActionResult InwardTracker(string? inwardNo)
        {
            InwardMasterVM vm = new InwardMasterVM();
            vm.SearchInwardNo = inwardNo;

            // user just loaded the page → DO NOT SHOW ERROR
            if (string.IsNullOrEmpty(inwardNo))
            {
                return View(vm);
            }

            vm.InwardMaster = _unitOfWork.InwardMaster.Get(u => u.InwardNo == inwardNo);

            if (vm.InwardMaster == null)
            {
                TempData["ErrorMessage"] = "No inward number found!";
            }

            return View(vm);
        }

        public IActionResult ForwardToDepartment(string? selectDept)
        {
            // This is a working code but i want onclick event so i am writing another code
            int deptId = Convert.ToInt32(selectDept);
            var deprtMembers = _unitOfWork.DepartmentMember.GetAll()
                .Where(u => u.DepartmentID == deptId).ToList();

            ForwardDepartmentVM vm = new ForwardDepartmentVM
            {
                selectDeptName = selectDept,
                InwardMasterList = _unitOfWork.InwardMaster.GetAll()
                .Where(u => u.Forwarded == false).ToList(),
                DepartmentList = _dropdownService.GetDepartments(),
                DeptMembersList = new List<SelectListItem>() // empty initially

            };

            return View(vm);
        }

        //public IActionResult ForwardToDepartment(int? id)
        //{
        //    ForwardDepartmentVM vm = new ForwardDepartmentVM
        //    {
        //        ForwardDepartment = new ForwardDepartment(),
        //        InwardMasterList = _unitOfWork.InwardMaster.GetAll().ToList(),
        //        DepartmentList = _dropdownService.GetOnlyDepartments(),
        //        DeptMembersList = new List<SelectListItem>() // empty initially
        //    };

        //    if(id==0)
        //    {
        //        return View(vm);
        //    }
        //    var forwardData = _unitOfWork.ForwardDepartment.Get(u => u.ForwardId == id);

        //    if (forwardData != null)
        //    {
        //        vm.ForwardDepartment = forwardData;

        //        // Get Members for selected department
        //        vm.DeptMembersList = _dropdownService.GetOnlyDepartments(forwardData.DepartmentID);

        //        // To show "Forwarded" text in the view
        //        ViewBag.IsForwarded = true;
        //    }
        //    else
        //    {
        //        ViewBag.IsForwarded = false;
        //    }

        //}

        public IActionResult GetMembersByDept(int departmentId)
        {
            var members = _unitOfWork.DepartmentMember
                .GetAll(u => u.DepartmentID == departmentId)
                .Select(m => new SelectListItem
                {
                    Text = m.FirstName,
                    Value = m.MemberId.ToString()
                })
                .ToList();

            return Json(members);
        }


        [HttpPost]
        public IActionResult ForwardToDepartment(ForwardDepartmentVM vm)
        {


            if (ModelState.IsValid)
            {
                if (vm.ForwardDepartment.ForwardId == 0)
                {
                    vm.ForwardDepartment.ForwardedDate = DateTime.Now;
                    vm.ForwardDepartment.ForwardedBy = "Admin";
                    _unitOfWork.ForwardDepartment.Add(vm.ForwardDepartment);

                    var obj = new InwardMaster
                    {
                        InwardID = vm.ForwardDepartment.InwardID,
                        Forwarded = true
                    };

                    // _unitOfWork.InwardMaster.UpdateForwardedStatus(vm.ForwardDepartment.InwardID, true);    // This 1st Method
                    _unitOfWork.InwardMaster.UpdateForwardedStatus(obj, "Forwarded");
                    TempData["success"] = "Added Successfully";
                }
                else
                {
                    _unitOfWork.ForwardDepartment.update(vm.ForwardDepartment);
                    TempData["success"] = "UpDated Successfully";
                }
                _unitOfWork.Save();
                return RedirectToAction("ForwardToDepartment");
            }
            vm.DepartmentList = _dropdownService.GetOnlyDepartments();
            vm.DeptMembersList = _dropdownService.GetMembers();
            vm.InwardMasterList = _unitOfWork.InwardMaster.GetAll().ToList();


            return View(vm);
        }

        public IActionResult ForwardedList()
        {
            ForwardDepartmentVM vm = new ForwardDepartmentVM()
            {
                ForwadrededList = _unitOfWork.ForwardDepartment.GetAll(includeProperties: "DepartmentMaster,DeptMembers").ToList()
            };
            return View(vm);
        }



        #region API Calls

        [HttpGet]
        public IActionResult GetAll()
        {
            List<InwardMaster> objInwards = _unitOfWork.InwardMaster.GetAll().ToList();
            return Json(new
            {
                data = objInwards
            });
        }

        //[HttpGet]
        //public IActionResult getForwardDataAll()
        //{
        //    List<ForwardDepartment> objForwrd = _unitOfWork.ForwardDepartment.GetAll(includeProperties: "DepartmentMaster,DeptMembers").ToList();
        //    return Json(new
        //    {
        //        data = objForwrd
        //    });
        //}

        [HttpPost]
        public IActionResult Delete(int? id)
        {
            var InwardToBeDeleted = _unitOfWork.InwardMaster.Get(u => u.InwardID == id);
            if (InwardToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }
            else
            {
                var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath,
                     InwardToBeDeleted.FilePath.TrimStart('\\'));

                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
                _unitOfWork.InwardMaster.Remove(InwardToBeDeleted);
                _unitOfWork.Save();
                return Json(new { success = true, message = "Delete Successful" });
            }
        }

        #endregion
    }
}
