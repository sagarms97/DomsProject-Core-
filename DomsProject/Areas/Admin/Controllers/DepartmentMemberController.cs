using DMS.DataAccess.Repository;
using DMS.DataAccess.Repository.IRepository;
using DMS.Models;
using DMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualBasic;

namespace DomsProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DepartmentMemberController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDropdownService _dropdownService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DepartmentMemberController(IUnitOfWork unitOfWork, IDropdownService dropdownService, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _dropdownService = dropdownService;
            _webHostEnvironment = webHostEnvironment;   // we will be able use wwwroot folder
        }

        public IActionResult AddMember(int? id)
        {
            DepartmentMemberVM vm = new()
            {
                //YearList = _unitOfWork.AcademicYear.GetAll().Select(u => new SelectListItem
                //{
                //    Text = u.AcademicYear,
                //    Value = u.AcademicYear
                //}),
                //DepartmentList = _unitOfWork.DepartmentMaster.GetAll().Select(u => new SelectListItem
                //{
                //    Text = u.DepartmentName,
                //    Value = u.DepartmentID.ToString()
                //}),

                // we are re-useabling the code instead of listing every time write once in IDropdownService page call anywhere
                //you have to register it in Program.cs page

                YearList = _dropdownService.GetAcademicYears(),
                DepartmentList = _dropdownService.GetDepartments(),
                DeptMembers = new DeptMembers()
            };
            if (id == null || id == 0)
            {
                return View(vm);
            }
            else
            {
                vm.DeptMembers = _unitOfWork.DepartmentMember.Get(u => u.MemberId == id);
                return View(vm);
            }
        }

        [HttpPost]
        public IActionResult AddMember(DepartmentMemberVM vm, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;  //we got the root path
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);   //RandomName + Extension
                    string MemberPhotoPath = Path.Combine(wwwRootPath, @"Images\Members");     //Location

                    //when imageurl is empty there may be not initialised in any input file
                    if (!string.IsNullOrEmpty(vm.DeptMembers.PhotoPath))
                    {
                        //Delete old image
                        var oldImagePath = Path.Combine(wwwRootPath, vm.DeptMembers.PhotoPath.TrimStart('\\'));

                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    //Let save the image
                    using (var fileStream = new FileStream(Path.Combine(MemberPhotoPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    vm.DeptMembers.PhotoPath = @"\Images\Members\" + fileName;
                }

                if (vm.DeptMembers.DepartmentID == -1)
                {
                    ModelState.AddModelError("DepartmentID", "Cannot save with 'All Departments'");

                    vm.YearList = _dropdownService.GetAcademicYears();
                    vm.DepartmentList = _dropdownService.GetDepartments();

                    return View(vm);
                }

                if (vm.DeptMembers.MemberId == 0)
                {
                    vm.DeptMembers.CreatedBy = "Admin";
                    vm.DeptMembers.CreatedDate = DateTime.Now;
                    vm.DeptMembers.UpdatedDate = DateTime.Now;
                    _unitOfWork.DepartmentMember.Add(vm.DeptMembers);
                    TempData["success"] = "Member Saved Successfully";
                }
            
                else
                {
                    vm.DeptMembers.UpdatedDate = DateTime.Now;
                    _unitOfWork.DepartmentMember.update(vm.DeptMembers);
                    TempData["success"] = "Member Updated Successfully";
                }
                _unitOfWork.Save();
                return RedirectToAction("MemberList");
            }
            else
            {
                vm.YearList = _dropdownService.GetAcademicYears();
                vm.DepartmentList = _dropdownService.GetDepartments();
                return View(vm);
            }
        }

        public IActionResult MemberList()
        {
            DepartmentMemberVM vm = new DepartmentMemberVM()
            {
                MembersList = _unitOfWork.DepartmentMember.GetAll(includeProperties:"DepartmentMaster").ToList()
            };
            return View(vm);
        }


        public IActionResult DeptWiseMemberList(string? selectDeptName)
        {
            DepartmentMemberVM vm = new DepartmentMemberVM();

            // Always load dropdown
            vm.DepartmentList = _dropdownService.GetDepartments();

            vm.selectDeptName = selectDeptName;

            if (!string.IsNullOrEmpty(selectDeptName) && selectDeptName != "-1")
            {
                vm.MembersList = _unitOfWork.DepartmentMember.GetAll()
                    .Where(x => x.DepartmentID.ToString() == selectDeptName)
                    .ToList();
            }
            else
            {
               // vm.MembersList = new List<DeptMembers>();   // empty list
                vm.MembersList = _unitOfWork.DepartmentMember.GetAll().ToList(); // All departments
            }


            return View(vm);
        }


        public IActionResult DeptMembersCount(string? selectDeptName)
        {
            DepartmentMemberVM vm = new DepartmentMemberVM
            {
                DepartmentList = _dropdownService.GetDepartments()
            };

            if (string.IsNullOrEmpty(selectDeptName))
            {
                vm.MembersCount = new List<DepartmentCountDTO>();
                return View(vm);
            }

            vm.selectDeptName = selectDeptName;

            IEnumerable<DeptMembers> data;

            // ✔ ALL departments
            if (selectDeptName == "-1")
            {
                data = _unitOfWork.DepartmentMember
                        .GetAll(includeProperties: "DepartmentMaster");
            }
            else
            {
                // ✔ Convert to ID
                if (!int.TryParse(selectDeptName, out int deptId))
                {
                    vm.MembersCount = new List<DepartmentCountDTO>();
                    return View(vm);
                }

                data = _unitOfWork.DepartmentMember
                        .GetAll(includeProperties: "DepartmentMaster")
                        .Where(u => u.DepartmentID == deptId);
            }

            // ✔ GROUP and COUNT
            var countData = data
                .GroupBy(u => u.DepartmentMaster.DepartmentName)
                .Select(g => new DepartmentCountDTO
                {
                    DepartmentName = g.Key,
                    Count = g.Count()
                })
                .ToList();

            // ✔ Add Total if ALL selected
            if (selectDeptName == "-1")
            {
                countData.Add(new DepartmentCountDTO
                {
                    DepartmentName = "TOTAL",
                    Count = countData.Sum(c => c.Count)
                });
            }

            vm.MembersCount = countData;

            return View(vm);
        }



        #region API Calls
        [HttpGet]
        public IActionResult GetAll()
        {
            List<DeptMembers> objMembList = _unitOfWork.DepartmentMember.GetAll(includeProperties: "DepartmentMaster").ToList();
            return Json(new
            {
                data = objMembList
            });
        }

        [HttpPost]
        public IActionResult Delete(int? id)
        {

            var MemberToBeDeleted = _unitOfWork.DepartmentMember.Get(u => u.MemberId == id);
            if (MemberToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }
            else
            {
                var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath,
                     MemberToBeDeleted.PhotoPath.TrimStart('\\'));

                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
                _unitOfWork.DepartmentMember.Remove(MemberToBeDeleted);
                _unitOfWork.Save();
                return Json(new { success = true, message = "Delete Successful" });
            }

        }

        #endregion
    }
}
