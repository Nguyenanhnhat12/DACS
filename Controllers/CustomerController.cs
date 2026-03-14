using DACS.Interfaces;
using DACS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace DACS.Controllers
{
    [Authorize(Roles = "Admin,Manage")]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly HttpClient _httpClient;
        private readonly ISettingService _settingService;

        public CustomerController(ApplicationDbContext context, IWebHostEnvironment env, ISettingService settingService)
        {
            _context = context;
            _env = env;
            _httpClient = new HttpClient();
            _settingService = settingService;
        }

        public IActionResult KhachHang(string search)
        {
            var customers = _context.Customers.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();
                customers = customers.Where(c =>
                    c.Name.ToLower().Contains(search) ||
                    c.Phone.ToLower().Contains(search) ||
                    c.LicensePlate.ToLower().Contains(search) ||
                    c.VehicleType.ToLower().Contains(search)
                );
            }

            return View("KhachHang", customers.ToList());
        }

        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            ViewBag.VehicleTypes = GetVehicleTypeSelectList();

            // Gửi cả 2 loại phí theo tháng
            ViewBag.MotoFeePerMonth = await _settingService.GetMotoFeePerMonthAsync();
            ViewBag.CarFeePerMonth = await _settingService.GetCarFeePerMonthAsync();


            return View();
        }


        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Add(Customer customer)
        {
            if (ModelState.IsValid)
            {
                var vn = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                customer.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vn);
                customer.ExpiryDate = customer.CreatedAt.AddDays(30);

                // ✅ Lấy phí theo loại xe (xe máy / ô tô)
                var fee = await _settingService.GetMonthlyFeeForVehicleTypeAsync(customer.VehicleType);

                _context.Customers.Add(customer);
                _context.SaveChanges();

                TempData["SuccessMessage"] = $"✅ Khách hàng đã được lưu thành công! Phí tháng: {fee:N0} đ";
                return RedirectToAction("KhachHang");
            }

            ViewBag.VehicleTypes = GetVehicleTypeSelectList();
            return View(customer);
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
                return NotFound();

            ViewBag.VehicleTypes = GetVehicleTypeSelectList();
            return View("Edit", customer);
        }

        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                var existing = _context.Customers.FirstOrDefault(c => c.Id == customer.Id);
                if (existing == null)
                    return NotFound();

                existing.Name = customer.Name;
                existing.Phone = customer.Phone;
                existing.LicensePlate = customer.LicensePlate;
                existing.VehicleType = customer.VehicleType;

                _context.SaveChanges();

                TempData["SuccessMessage"] = "✅ Cập nhật thông tin khách hàng thành công!";
                return RedirectToAction("KhachHang");
            }

            ViewBag.VehicleTypes = GetVehicleTypeSelectList();
            return View("Edit", customer);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                TempData["ErrorMessage"] = "❌ Không tìm thấy khách hàng.";
                return RedirectToAction("KhachHang");
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "✅ Khách hàng đã được xóa thành công!";
            return RedirectToAction("KhachHang");
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var fee = await _settingService.GetMonthlyFeeAsync();
            ViewBag.MonthlyFee = fee;
            ViewBag.VehicleTypes = GetVehicleTypeSelectList();
            return View();
        }

        private List<SelectListItem> GetVehicleTypeSelectList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Xe máy", Text = "Xe máy" },
                new SelectListItem { Value = "Ô tô", Text = "Ô tô" }
            };
        }
        // Giả định bạn đang ở trong CustomerController.cs

        [HttpPost]
        public IActionResult GiaHan(int id)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                TempData["ErrorMessage"] = "⛔️ Không tìm thấy khách hàng.";
                return RedirectToAction("KhachHang");
            }

            // Lấy ngày hết hạn hiện tại hoặc tính từ CreatedAt + 30 ngày
            var newStart = customer.ExpiryDate > DateTime.Now ? customer.ExpiryDate : DateTime.Now;
            customer.ExpiryDate = newStart.AddDays(30);

            _context.SaveChanges();
            TempData["SuccessMessage"] = "✅ Gia hạn thành công!";

            return RedirectToAction("KhachHang");
        }

    }
}
