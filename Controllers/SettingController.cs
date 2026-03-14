//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using DACS.Interfaces;
//using DACS.Models;
//using DACS.Models.ViewModel;
//using Microsoft.AspNetCore.Authorization;

//namespace DACS.Controllers
//{
//    [Authorize(Roles = "Admin,Author")]
//    public class SettingController : Controller
//    {
//        private readonly ISettingService _settingService;
//        private readonly UserManager<ApplicationUser> _userManager;
//        private readonly RoleManager<IdentityRole> _roleManager;

//        public SettingController(
//            ISettingService settingService,
//            UserManager<ApplicationUser> userManager,
//            RoleManager<IdentityRole> roleManager)
//        {
//            _settingService = settingService;
//            _userManager = userManager;
//            _roleManager = roleManager;
//        }

//        [HttpGet]
//        public async Task<IActionResult> Index()
//        {
//            var model = await LoadSettingModelAsync();

//            var users = _userManager.Users.ToList();
//            var roles = _roleManager.Roles.Select(r => r.Name).ToList();

//            var userRolesList = new List<UserRoleViewModel>();
//            foreach (var user in users)
//            {
//                var userRole = await _userManager.GetRolesAsync(user);
//                userRolesList.Add(new UserRoleViewModel
//                {
//                    UserId = user.Id,
//                    UserName = user.UserName,
//                    FullName = user.FullName,
//                    CurrentRole = userRole.FirstOrDefault() ?? "Chưa phân quyền",
//                    AllRoles = roles
//                });
//            }

//            ViewBag.UserRoles = userRolesList;

//            return View(model);
//        }


//        [HttpPost]
//        public async Task<IActionResult> Update(
//            decimal motoHour, decimal motoMonth,
//            decimal carHour, decimal carMonth,
//            decimal motoOvernight, decimal carOvernight)
//        {
//            try
//            {
//                await _settingService.UpdateSettingAsync(motoHour, motoMonth, carHour, carMonth, motoOvernight, carOvernight);
//                TempData["Success"] = "✅ Cập nhật phí gửi xe thành công!";
//            }
//            catch
//            {
//                TempData["Error"] = "❌ Cập nhật thất bại. Vui lòng thử lại.";
//            }

//            var model = await LoadSettingModelAsync();
//            ViewBag.Users = _userManager.Users.ToList();
//            ViewBag.Roles = _roleManager.Roles.ToList();
//            return View("Index", model);
//        }

//        [HttpPost]
//        public async Task<IActionResult> UpdateNightTime(TimeSpan nightStart, TimeSpan nightEnd)
//        {
//            try
//            {
//                await _settingService.UpdateNightTimeAsync(nightStart, nightEnd);
//                TempData["Success"] = "🌙 Đã cập nhật thời gian ban đêm thành công!";
//            }
//            catch
//            {
//                TempData["Error"] = "❌ Lỗi khi cập nhật thời gian ban đêm!";
//            }

//            var model = await LoadSettingModelAsync();
//            ViewBag.Users = _userManager.Users.ToList();
//            ViewBag.Roles = _roleManager.Roles.ToList();
//            return View("Index", model);
//        }

//        [HttpPost]
//        public async Task<IActionResult> UpdateRole(string userId, string role)
//        {
//            var user = await _userManager.FindByIdAsync(userId);
//            if (user == null)
//            {
//                TempData["Error"] = "❌ Không tìm thấy người dùng.";
//                return RedirectToAction("Index");
//            }

//            var currentRoles = await _userManager.GetRolesAsync(user);
//            await _userManager.RemoveFromRolesAsync(user, currentRoles); // Xoá tất cả vai trò cũ
//            await _userManager.AddToRoleAsync(user, role); // Gán vai trò mới

//            TempData["Success"] = $"✅ Đã cập nhật vai trò của {user.FullName} thành {role}.";
//            return RedirectToAction("Index");
//        }

//        // Dùng chung để load dữ liệu Setting
//        private async Task<Setting> LoadSettingModelAsync()
//        {
//            return new Setting
//            {
//                CarFeePerHour = await _settingService.GetCarFeePerHourAsync(),
//                CarFeePerMonth = await _settingService.GetCarFeePerMonthAsync(),
//                CarOvernightFee = await _settingService.GetCarOvernightFeeAsync(),
//                MotoFeePerHour = await _settingService.GetMotoFeePerHourAsync(),
//                MotoFeePerMonth = await _settingService.GetMotoFeePerMonthAsync(),
//                MotoOvernightFee = await _settingService.GetMotoOvernightFeeAsync(),
//                NightStart = await _settingService.GetNightStartAsync(),
//                NightEnd = await _settingService.GetNightEndAsync()
//            };
//        }
//    }
//}
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using DACS.Interfaces;
using DACS.Models;
using DACS.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;

namespace DACS.Controllers
{
    [Authorize(Roles = "Admin,Author,Manage")]
    public class SettingController : Controller
    {
        private readonly ISettingService _settingService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SettingController(
            ISettingService settingService,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _settingService = settingService;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await LoadSettingModelAsync();

            // Load danh sách user + role để phân quyền
            var users = _userManager.Users.ToList();
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();

            var userRolesList = new List<UserRoleViewModel>();
            foreach (var user in users)
            {
                var userRole = await _userManager.GetRolesAsync(user);
                userRolesList.Add(new UserRoleViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    CurrentRole = userRole.FirstOrDefault() ?? "Chưa phân quyền",
                    AllRoles = roles
                });
            }

            ViewBag.UserRoles = userRolesList;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(
            decimal motoHour, decimal motoMonth,
            decimal carHour, decimal carMonth,
            decimal motoOvernight, decimal carOvernight)
        {
            try
            {
                await _settingService.UpdateSettingAsync(motoHour, motoMonth, carHour, carMonth, motoOvernight, carOvernight);
                TempData["Success"] = "✅ Cập nhật phí gửi xe thành công!";
            }
            catch
            {
                TempData["Error"] = "❌ Cập nhật thất bại. Vui lòng thử lại.";
            }

            var model = await LoadSettingModelAsync();
            ViewBag.UserRoles = await LoadUserRolesAsync(); // Đảm bảo load lại đúng dữ liệu
            return View("Index", model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateNightTime(TimeSpan nightStart, TimeSpan nightEnd)
        {
            try
            {
                await _settingService.UpdateNightTimeAsync(nightStart, nightEnd);
                TempData["Success"] = "🌙 Đã cập nhật thời gian ban đêm thành công!";
            }
            catch
            {
                TempData["Error"] = "❌ Lỗi khi cập nhật thời gian ban đêm!";
            }

            var model = await LoadSettingModelAsync();
            ViewBag.UserRoles = await LoadUserRolesAsync();
            return View("Index", model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] // ❗ Chỉ Admin mới được cập nhật quyền
        public async Task<IActionResult> UpdateRole(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "❌ Không tìm thấy người dùng.";
                return RedirectToAction("Index");
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, role);

            TempData["Success"] = $"✅ Đã cập nhật vai trò của {user.FullName} thành {role}.";
            return RedirectToAction("Index");
        }

        // Load thông tin phí gửi xe và thời gian ban đêm
        private async Task<Setting> LoadSettingModelAsync()
        {
            return new Setting
            {
                CarFeePerHour = await _settingService.GetCarFeePerHourAsync(),
                CarFeePerMonth = await _settingService.GetCarFeePerMonthAsync(),
                CarOvernightFee = await _settingService.GetCarOvernightFeeAsync(),
                MotoFeePerHour = await _settingService.GetMotoFeePerHourAsync(),
                MotoFeePerMonth = await _settingService.GetMotoFeePerMonthAsync(),
                MotoOvernightFee = await _settingService.GetMotoOvernightFeeAsync(),
                NightStart = await _settingService.GetNightStartAsync(),
                NightEnd = await _settingService.GetNightEndAsync()
            };
        }

        // Load danh sách user + role cho ViewBag.UserRoles
        private async Task<List<UserRoleViewModel>> LoadUserRolesAsync()
        {
            var users = _userManager.Users.ToList();
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();

            var result = new List<UserRoleViewModel>();
            foreach (var user in users)
            {
                var userRole = await _userManager.GetRolesAsync(user);
                result.Add(new UserRoleViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    CurrentRole = userRole.FirstOrDefault() ?? "Chưa phân quyền",
                    AllRoles = roles
                });
            }

            return result;
        }
    }
}
