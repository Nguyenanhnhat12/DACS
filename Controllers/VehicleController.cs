//using DACS.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.AspNetCore.Hosting;
//using System;
//using System.IO;
//using System.Linq;
//using System.Net.Http;
//using System.Text.Json;
//using System.Threading.Tasks;
//using DACS.Models.ViewModel;
//using DACS.Interfaces;
//using Microsoft.AspNetCore.Authorization;

//namespace DACS.Controllers
//{
//    [Authorize(Roles = "Admin,Author,Manage")]
//    public class VehicleController : Controller
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly IWebHostEnvironment _env;
//        private readonly HttpClient _httpClient;
//        private readonly ISettingService _settingService;
//        public VehicleController(ApplicationDbContext context, IWebHostEnvironment env, ISettingService settingService)
//        {
//            _context = context;
//            _env = env;
//            _httpClient = new HttpClient();
//            _settingService = settingService; // ✅ gán service
//        }

//        public IActionResult DashBoard()
//        {
//            var slots = _context.ParkingSlots
//            .Include(s => s.Vehicle) // ← dòng này rất quan trọng!
//            .ToList();

//            var viewModel = new DashBoardViewModel
//            {
//                ParkingSlots = slots
//            };

//            return View(viewModel);

//        }


//        public IActionResult DetectXeVao() => View();

//        public IActionResult DetectXeRa() => View();
//        public IActionResult Statistics() => View();

//        [HttpPost]
//        public async Task<IActionResult> SaveVehicleFromView([FromBody] VehicleViewModel model)
//        {
//            if (model == null || string.IsNullOrEmpty(model.LicensePlate))
//                return Json(new { success = false, message = "❌ Thiếu dữ liệu hoặc biển số trống" });

//            var slot = _context.ParkingSlots
//                .Where(s => !s.IsOccupied)
//                .OrderBy(r => Guid.NewGuid())
//                .FirstOrDefault();

//            if (slot == null)
//                return Json(new { success = false, message = "❌ Không còn chỗ đậu trống" });

//            // ✅ Lấy thời gian Việt Nam chính xác
//            TimeZoneInfo vietnamZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
//            DateTime vietnamTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vietnamZone);

//            // Lưu ảnh biển số
//            var fileName = $"plate_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
//            var savePath = Path.Combine(_env.WebRootPath, "uploads", "plates");
//            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
//            var filePath = Path.Combine(savePath, fileName);
//            var imageBytes = Convert.FromBase64String(model.ImageBase64);
//            await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

//            var vehicle = new Vehicle
//            {
//                LicensePlate = model.LicensePlate,
//                TimeIn = vietnamTime, // ✅ Gán giờ Việt Nam chính xác
//                IsRegularCustomer = false,
//                ParkingSlotId = slot.Id,
//                ParkingPosition = $"{slot.Floor}-{slot.Area}-{slot.SlotNumber}",
//            };

//            slot.IsOccupied = true;
//            _context.Vehicles.Add(vehicle);
//            await _context.SaveChangesAsync();

//            return Json(new { success = true, message = "✅ Đã lưu xe vào bãi", plate = model.LicensePlate });
//        }
//        [HttpGet]
//        public IActionResult GetVehicleInOutStatsByDate(string date)
//        {
//            if (!DateTime.TryParse(date, out DateTime parsedDate))
//            {
//                return BadRequest(new { message = "❌ Ngày không hợp lệ" });
//            }

//            var vehiclesIn = _context.Vehicles.Count(v => v.TimeIn.Date == parsedDate.Date);
//            var vehiclesOut = _context.VehicleOuts.Count(v => v.TimeOut.Date == parsedDate.Date);

//            return Json(new
//            {
//                date = parsedDate.ToString("yyyy-MM-dd"),
//                vehiclesIn = vehiclesIn,
//                vehiclesOut = vehiclesOut
//            });
//        }

//        [HttpGet]
//        public IActionResult GetRevenueStatsRange(DateTime from, DateTime to)
//        {
//            var stats = _context.VehicleOuts
//                .Where(v => v.TimeOut.Date >= from.Date && v.TimeOut.Date <= to.Date)
//                .GroupBy(v => v.TimeOut.Date)
//                .Select(g => new
//                {
//                    Date = g.Key,
//                    RegularCustomerRevenue = g.Where(v => v.IsRegularCustomer).Sum(v => 150000), // giả định phí cố định
//                    WalkInCustomerRevenue = g.Where(v => !v.IsRegularCustomer).Sum(v => v.Fee)
//                })
//                .OrderBy(x => x.Date)
//                .ToList();

//            return Json(stats);
//        }

//        [HttpGet]

//        public IActionResult VehiclesExited()
//        {
//            var data = _context.VehicleOuts
//                .OrderByDescending(v => v.TimeOut)
//                .ToList();

//            var motorcycles = data.Where(v =>
//                v.LicensePlate.ToUpper().Contains("C") ||
//                v.LicensePlate.ToUpper().Contains("D") ||
//                v.LicensePlate.ToUpper().Contains("E") ||
//                v.LicensePlate.ToUpper().Contains("F")).ToList();

//            var cars = data.Except(motorcycles).ToList();

//            var model = new VehiclesExitedViewModel
//            {
//                Motorcycles = motorcycles,
//                Cars = cars
//            };

//            return View(model);
//        }





//        [HttpPost]
//        public async Task<IActionResult> RemoveVehicleByPlate([FromBody] string plate)
//        {
//            if (string.IsNullOrWhiteSpace(plate))
//                return Json(new { success = false, message = "❌ Biển số trống" });

//            var vehicle = await _context.Vehicles
//                .Include(v => v.ParkingSlot)
//                .FirstOrDefaultAsync(v => v.LicensePlate == plate);

//            if (vehicle == null)
//                return Json(new { success = false, message = "❌ Không tìm thấy xe trong bãi" });

//            // Lấy thông tin cấu hình
//            var nightStart = await _settingService.GetNightStartAsync(); // e.g. 22:00
//            var nightEnd = await _settingService.GetNightEndAsync();     // e.g. 06:00
//            var now = DateTime.Now;
//            var timeIn = vehicle.TimeIn;
//            var duration = now - timeIn;
//            var hours = Math.Ceiling(duration.TotalHours);

//            // Kiểm tra loại xe và lấy phí tương ứng
//            bool isMoto = IsMotorcycle(vehicle);
//            int feePerHour = isMoto
//                ? await _settingService.GetMotoFeePerHourAsync()
//                : await _settingService.GetCarFeePerHourAsync();

//            int overnightFee = isMoto
//                ? await _settingService.GetMotoOvernightFeeAsync()
//                : await _settingService.GetCarOvernightFeeAsync();

//            // Kiểm tra khách quen
//            var isRegular = _context.Customers
//                .Any(c => c.LicensePlate.Trim().ToLower() == plate.Trim().ToLower());

//            // Tính phí nếu không phải khách quen
//            bool isOvernight = timeIn.TimeOfDay >= nightStart || now.TimeOfDay <= nightEnd || timeIn.Date < now.Date;
//            double totalFee = isRegular ? 0 : (isOvernight ? overnightFee : hours * feePerHour);

//            // Lưu bản ghi VehicleOut
//            var vehicleOut = new VehicleOut
//            {
//                LicensePlate = vehicle.LicensePlate,
//                TimeIn = vehicle.TimeIn,
//                TimeOut = now,
//                ParkingPosition = vehicle.ParkingSlot != null
//                    ? $"{vehicle.ParkingSlot.Floor}-{vehicle.ParkingSlot.Area}-{vehicle.ParkingSlot.SlotNumber}"
//                    : "Không rõ",
//                IsRegularCustomer = isRegular,
//                Fee = totalFee
//            };

//            _context.VehicleOuts.Add(vehicleOut);

//            if (vehicle.ParkingSlot != null)
//                vehicle.ParkingSlot.IsOccupied = false;

//            _context.Vehicles.Remove(vehicle);
//            await _context.SaveChangesAsync();

//            return Json(new
//            {
//                success = true,
//                message = "✅ Xe đã rời khỏi bãi",
//                plate = plate,
//                timeIn = timeIn.ToString("HH:mm dd/MM/yyyy"),
//                timeOut = now.ToString("HH:mm dd/MM/yyyy"),
//                duration = $"{(int)duration.TotalHours} giờ {duration.Minutes} phút",
//                fee = $"{totalFee:N0} VNĐ"
//            });
//        }





//        //[HttpPost]
//        //public async Task<IActionResult> SaveVehicleFromPython()
//        //{
//        //    try
//        //    {
//        //        var response = await _httpClient.GetAsync("http://127.0.0.1:5000/plate_result");
//        //        if (!response.IsSuccessStatusCode)
//        //            return Json(new { message = "❌ Không kết nối được Python server" });

//        //        var resultJson = await response.Content.ReadAsStringAsync();
//        //        Console.WriteLine("🔍 Kết quả từ Python (JSON): " + resultJson);  // ✅ GHI RA TOÀN BỘ JSON

//        //        var result = JsonSerializer.Deserialize<OCRResult>(resultJson);

//        //        if (result == null)
//        //        {
//        //            Console.WriteLine("❌ Lỗi: Dữ liệu từ server Python bị null");
//        //            return Json(new { message = "❌ Không nhận được dữ liệu hợp lệ từ Python", plate = "" });
//        //        }

//        //        Console.WriteLine("📌 Plate: " + result.Plate);
//        //        Console.WriteLine("📌 ImageBase64 is null? " + (result.ImageBase64 == null));

//        //        if (string.IsNullOrEmpty(result.Plate))
//        //        {
//        //            return Json(new { message = "❌ Biển số trống (Plate rỗng)", plate = "" });
//        //        }

//        //        if (string.IsNullOrEmpty(result.ImageBase64))
//        //        {
//        //            return Json(new { message = "❌ Không có ảnh cắt biển số (ImageBase64 null)", plate = result.Plate });
//        //        }

//        //        var oldRecord = _context.Vehicles
//        //            .Where(v => v.LicensePlate == result.Plate && v.IsRegularCustomer)
//        //            .OrderByDescending(v => v.TimeIn)
//        //            .FirstOrDefault();

//        //        var chosenSlot = _context.ParkingSlots
//        //            .Where(s => !s.IsOccupied)
//        //            .OrderBy(r => Guid.NewGuid())
//        //            .FirstOrDefault();

//        //        if (chosenSlot == null)
//        //        {
//        //            return Json(new { message = "❌ Không còn chỗ đậu xe trống", plate = result.Plate });
//        //        }

//        //        var fileName = $"plate_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
//        //        var savePath = Path.Combine(_env.WebRootPath, "uploads", "plates");
//        //        if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
//        //        var filePath = Path.Combine(savePath, fileName);
//        //        var imageBytes = Convert.FromBase64String(result.ImageBase64);
//        //        await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

//        //        var newVehicle = new Vehicle
//        //        {
//        //            LicensePlate = result.Plate,
//        //            TimeIn = DateTime.Now,
//        //            IsRegularCustomer = oldRecord != null,
//        //            ParkingSlotId = chosenSlot.Id
//        //        };

//        //        chosenSlot.IsOccupied = true;
//        //        _context.Vehicles.Add(newVehicle);
//        //        await _context.SaveChangesAsync();

//        //        return Json(new
//        //        {
//        //            message = "✅ Xe đã lưu vào bãi",
//        //            plate = result.Plate,
//        //            timeIn = newVehicle.TimeIn.ToString("HH:mm:ss dd/MM/yyyy")
//        //        });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Console.WriteLine("❌ Exception: " + ex.Message);
//        //        return Json(new { message = $"❌ Lỗi hệ thống: {ex.Message}", plate = "" });
//        //    }
//        //}
//        [Authorize(Roles = "User,Admin,Author,Manage")]
//        [HttpGet]
//        public IActionResult CurrentVehicles(bool isAjax = false)
//        {
//            var vehicles = _context.Vehicles.Include(v => v.ParkingSlot).ToList();
//            var customerPlates = _context.Customers
//                .Select(c => c.LicensePlate.ToLower().Trim()) // chuẩn hóa để so sánh
//                .ToHashSet(); // tra cứu nhanh

//            var model = new
//            {
//                Motorcycles = vehicles.Where(v => IsMotorcycle(v)).Select(v => new
//                {
//                    v.LicensePlate,
//                    v.TimeIn,
//                    ParkingSlot = $"{v.ParkingSlot.Floor}-{v.ParkingSlot.Area}-{v.ParkingSlot.SlotNumber}",
//                    CustomerType = customerPlates.Contains(v.LicensePlate.ToLower().Trim()) ? "Khách quen" : "Khách vãng lai"
//                }).ToList(),

//                Cars = vehicles.Where(v => !IsMotorcycle(v)).Select(v => new
//                {
//                    v.LicensePlate,
//                    v.TimeIn,
//                    ParkingSlot = $"{v.ParkingSlot.Floor}-{v.ParkingSlot.Area}-{v.ParkingSlot.SlotNumber}",
//                    CustomerType = customerPlates.Contains(v.LicensePlate.ToLower().Trim()) ? "Khách quen" : "Khách vãng lai"
//                }).ToList()
//            };

//            if (isAjax || Request.Headers["X-Requested-With"] == "XMLHttpRequest")
//            {
//                return Json(model);
//            }

//            return View(model);
//        }


//        private bool IsMotorcycle(Vehicle v)
//        {
//            var plate = v.LicensePlate.ToUpper();
//            return plate.Contains("C") || plate.Contains("D") || plate.Contains("E") || plate.Contains("F");
//        }

//        private class OCRResult
//        {
//            public string Plate { get; set; } = string.Empty;
//            public string[] Characters { get; set; }
//            public string ImageBase64 { get; set; }
//        }

//        [HttpGet]
//        public IActionResult FindSlotByPlate(string plate)
//        {
//            if (string.IsNullOrWhiteSpace(plate))
//                return Json(new { success = false, message = "❌ Biển số trống" });

//            var vehicle = _context.Vehicles
//                .Include(v => v.ParkingSlot)
//                .FirstOrDefault(v => v.LicensePlate == plate);

//            if (vehicle == null || vehicle.ParkingSlot == null)
//                return Json(new { success = false, message = "❌ Không tìm thấy xe trong bãi" });

//            return Json(new
//            {
//                success = true,
//                slotId = $"slot-{vehicle.ParkingSlot.Floor}-{vehicle.ParkingSlot.Area}-{vehicle.ParkingSlot.SlotNumber}"
//            });
//        }
//        [HttpGet]
//        public IActionResult GetRegularCustomerStats()
//        {
//            var motorcycles = _context.Customers
//                .Where(c => c.VehicleType == "Xe Máy")
//                .Count();

//            var cars = _context.Customers
//                .Where(c => c.VehicleType == "Ô Tô")
//                .Count();

//            return Json(new
//            {
//                Motorcycles = motorcycles,
//                Cars = cars
//            });
//        }
//        [HttpGet]
//        public IActionResult GetVehicleInOutStats()
//        {
//            var inStats = _context.Vehicles
//                .GroupBy(v => v.TimeIn.Date)
//                .Select(g => new
//                {
//                    Date = g.Key,
//                    VehiclesIn = g.Count(),
//                    VehiclesOut = 0
//                }).ToList();

//            var outStats = _context.VehicleOuts
//                .GroupBy(v => v.TimeOut.Date)
//                .Select(g => new
//                {
//                    Date = g.Key,
//                    VehiclesIn = 0,
//                    VehiclesOut = g.Count()
//                }).ToList();

//            var merged = inStats
//                .Concat(outStats) // ✅ Dùng Concat vì cùng kiểu
//                .GroupBy(x => x.Date)
//                .Select(g => new
//                {
//                    Date = g.Key,
//                    VehiclesIn = g.Sum(x => x.VehiclesIn),
//                    VehiclesOut = g.Sum(x => x.VehiclesOut)
//                })
//                .OrderBy(x => x.Date)
//                .ToList();

//            return Json(merged);
//        }


//        [HttpGet]
//        public IActionResult GetRevenueStats()
//        {
//            var stats = _context.VehicleOuts
//                .GroupBy(v => v.TimeOut.Date)
//                .Select(g => new
//                {
//                    Date = g.Key,
//                    RegularCustomerRevenue = g.Where(v => v.IsRegularCustomer).Sum(v => 150000), // Phí khách quen
//                    WalkInCustomerRevenue = g.Where(v => !v.IsRegularCustomer).Sum(v => v.Fee) // Phí khách vãng lai
//                })
//                .ToList();

//            return Json(stats);
//        }
//        [HttpGet]
//        public IActionResult GetVehicleInOutByHour()
//        {
//            var inStats = _context.Vehicles
//                .GroupBy(v => v.TimeIn.Hour)
//                .Select(g => new
//                {
//                    Hour = g.Key,
//                    VehiclesIn = g.Count(),
//                    VehiclesOut = 0
//                }).ToList();

//            var outStats = _context.VehicleOuts
//                .GroupBy(v => v.TimeOut.Hour)
//                .Select(g => new
//                {
//                    Hour = g.Key,
//                    VehiclesIn = 0,
//                    VehiclesOut = g.Count()
//                }).ToList();

//            var merged = inStats
//                .Concat(outStats)
//                .GroupBy(x => x.Hour)
//                .Select(g => new
//                {
//                    Hour = g.Key,
//                    VehiclesIn = g.Sum(x => x.VehiclesIn),
//                    VehiclesOut = g.Sum(x => x.VehiclesOut)
//                })
//                .OrderBy(x => x.Hour)
//                .ToList();

//            return Json(merged);
//        }
//    }
//}

using DACS.Models;
using DACS.Models.ViewModel;
using DACS.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace DACS.Controllers
{
    [Authorize(Roles = "Admin,Author,Manage")]
    public class VehicleController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly HttpClient _httpClient;
        private readonly ISettingService _settingService;

        public VehicleController(ApplicationDbContext context, IWebHostEnvironment env, ISettingService settingService)
        {
            _context = context;
            _env = env;
            _httpClient = new HttpClient();
            _settingService = settingService;
        }

        public IActionResult DashBoard()
        {
            var slots = _context.ParkingSlots.Include(s => s.Vehicle).ToList();
            var viewModel = new DashBoardViewModel { ParkingSlots = slots };
            return View(viewModel);
        }

        public IActionResult DetectXeVao() => View();
        public IActionResult DetectXeRa() => View();
        public IActionResult Statistics() => View();

        [HttpPost]
        public async Task<IActionResult> SaveVehicleFromView([FromBody] VehicleViewModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.LicensePlate))
                return Json(new { success = false, message = "❌ Thiếu dữ liệu hoặc biển số trống" });

            var slot = _context.ParkingSlots.Where(s => !s.IsOccupied).OrderBy(r => Guid.NewGuid()).FirstOrDefault();
            if (slot == null)
                return Json(new { success = false, message = "❌ Không còn chỗ đậu trống" });

            TimeZoneInfo vnZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            DateTime timeIn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vnZone);

            var fileName = $"plate_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
            var savePath = Path.Combine(_env.WebRootPath, "uploads", "plates");
            Directory.CreateDirectory(savePath);
            var filePath = Path.Combine(savePath, fileName);
            await System.IO.File.WriteAllBytesAsync(filePath, Convert.FromBase64String(model.ImageBase64));

            var vehicle = new Vehicle
            {
                LicensePlate = model.LicensePlate,
                TimeIn = timeIn,
                IsRegularCustomer = false,
                ParkingSlotId = slot.Id,
                ParkingPosition = $"{slot.Floor}-{slot.Area}-{slot.SlotNumber}",
            };

            slot.IsOccupied = true;
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "✅ Đã lưu xe vào bãi", plate = model.LicensePlate });
        }

        [Authorize(Roles = "User,Admin,Author,Manage")]
        [HttpGet]
        public IActionResult CurrentVehicles(bool isAjax = false)
        {
            var vehicles = _context.Vehicles.Include(v => v.ParkingSlot).ToList();
            var customerPlates = _context.Customers.Select(c => c.LicensePlate.ToLower().Trim()).ToHashSet();

            var model = new
            {
                Motorcycles = vehicles.Where(IsMotorcycle).Select(v => new
                {
                    v.LicensePlate,
                    v.TimeIn,
                    ParkingSlot = $"{v.ParkingSlot.Floor}-{v.ParkingSlot.Area}-{v.ParkingSlot.SlotNumber}",
                    CustomerType = customerPlates.Contains(v.LicensePlate.ToLower().Trim()) ? "Khách quen" : "Khách vãng lai"
                }),
                Cars = vehicles.Where(v => !IsMotorcycle(v)).Select(v => new
                {
                    v.LicensePlate,
                    v.TimeIn,
                    ParkingSlot = $"{v.ParkingSlot.Floor}-{v.ParkingSlot.Area}-{v.ParkingSlot.SlotNumber}",
                    CustomerType = customerPlates.Contains(v.LicensePlate.ToLower().Trim()) ? "Khách quen" : "Khách vãng lai"
                })
            };

            if (isAjax || Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveVehicleByPlate([FromBody] string plate)
        {
            if (string.IsNullOrWhiteSpace(plate))
                return Json(new { success = false, message = "❌ Biển số trống" });

            var vehicle = await _context.Vehicles.Include(v => v.ParkingSlot).FirstOrDefaultAsync(v => v.LicensePlate == plate);
            if (vehicle == null)
                return Json(new { success = false, message = "❌ Không tìm thấy xe trong bãi" });

            var nightStart = await _settingService.GetNightStartAsync();
            var nightEnd = await _settingService.GetNightEndAsync();
            var now = DateTime.Now;
            var duration = now - vehicle.TimeIn;
            var hours = Math.Ceiling(duration.TotalHours);

            bool isMoto = IsMotorcycle(vehicle);
            int feePerHour = isMoto ? await _settingService.GetMotoFeePerHourAsync() : await _settingService.GetCarFeePerHourAsync();
            int overnightFee = isMoto ? await _settingService.GetMotoOvernightFeeAsync() : await _settingService.GetCarOvernightFeeAsync();

            var isRegular = _context.Customers.Any(c => c.LicensePlate.Trim().ToLower() == plate.Trim().ToLower());
            bool isOvernight = vehicle.TimeIn.TimeOfDay >= nightStart || now.TimeOfDay <= nightEnd || vehicle.TimeIn.Date < now.Date;
            double totalFee = isRegular ? 0 : (isOvernight ? overnightFee : hours * feePerHour);

            var vehicleOut = new VehicleOut
            {
                LicensePlate = vehicle.LicensePlate,
                TimeIn = vehicle.TimeIn,
                TimeOut = now,
                ParkingPosition = vehicle.ParkingSlot != null
                    ? $"{vehicle.ParkingSlot.Floor}-{vehicle.ParkingSlot.Area}-{vehicle.ParkingSlot.SlotNumber}"
                    : "Không rõ",
                IsRegularCustomer = isRegular,
                Fee = totalFee
            };

            _context.VehicleOuts.Add(vehicleOut);
            if (vehicle.ParkingSlot != null) vehicle.ParkingSlot.IsOccupied = false;
            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "✅ Xe đã rời khỏi bãi",
                plate,
                timeIn = vehicle.TimeIn.ToString("HH:mm dd/MM/yyyy"),
                timeOut = now.ToString("HH:mm dd/MM/yyyy"),
                duration = $"{(int)duration.TotalHours} giờ {duration.Minutes} phút",
                fee = $"{totalFee:N0} VNĐ"
            });
        }

        [HttpGet]
        public IActionResult VehiclesExited()
        {
            var data = _context.VehicleOuts.OrderByDescending(v => v.TimeOut).ToList();

            var motorcycles = data.Where(IsMotorcycle).ToList();
            var cars = data.Except(motorcycles).ToList();

            var model = new VehiclesExitedViewModel
            {
                Motorcycles = motorcycles,
                Cars = cars
            };

            return View(model);
        }
        private bool IsMotorcycle(VehicleOut v)
        {
            var plate = v.LicensePlate.ToUpper();
            return plate.Contains("C") || plate.Contains("D") || plate.Contains("E") || plate.Contains("F");
        }

        [HttpGet]
        public IActionResult FindSlotByPlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate))
                return Json(new { success = false, message = "❌ Biển số trống" });

            var vehicle = _context.Vehicles.Include(v => v.ParkingSlot).FirstOrDefault(v => v.LicensePlate == plate);
            if (vehicle == null || vehicle.ParkingSlot == null)
                return Json(new { success = false, message = "❌ Không tìm thấy xe trong bãi" });

            return Json(new
            {
                success = true,
                slotId = $"slot-{vehicle.ParkingSlot.Floor}-{vehicle.ParkingSlot.Area}-{vehicle.ParkingSlot.SlotNumber}"
            });
        }

        [HttpGet]
        public IActionResult GetRegularCustomerStats()
        {
            var motorcycles = _context.Customers.Count(c => c.VehicleType == "Xe Máy");
            var cars = _context.Customers.Count(c => c.VehicleType == "Ô Tô");

            return Json(new { Motorcycles = motorcycles, Cars = cars });
        }

        [HttpGet]
        public IActionResult GetVehicleInOutStats()
        {
            var inStats = _context.Vehicles.GroupBy(v => v.TimeIn.Date).Select(g => new
            {
                Date = g.Key,
                VehiclesIn = g.Count(),
                VehiclesOut = 0
            });

            var outStats = _context.VehicleOuts.GroupBy(v => v.TimeOut.Date).Select(g => new
            {
                Date = g.Key,
                VehiclesIn = 0,
                VehiclesOut = g.Count()
            });

            var merged = inStats.Concat(outStats)
                .GroupBy(x => x.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    VehiclesIn = g.Sum(x => x.VehiclesIn),
                    VehiclesOut = g.Sum(x => x.VehiclesOut)
                })
                .OrderBy(x => x.Date)
                .ToList();

            return Json(merged);
        }

        [HttpGet]
        public IActionResult GetVehicleInOutStatsByDate(string date)
        {
            if (!DateTime.TryParse(date, out DateTime parsedDate))
                return BadRequest(new { message = "❌ Ngày không hợp lệ" });

            var vehiclesIn = _context.Vehicles.Count(v => v.TimeIn.Date == parsedDate.Date);
            var vehiclesOut = _context.VehicleOuts.Count(v => v.TimeOut.Date == parsedDate.Date);

            return Json(new
            {
                date = parsedDate.ToString("yyyy-MM-dd"),
                vehiclesIn,
                vehiclesOut
            });
        }

        [HttpGet]
        public IActionResult GetVehicleInOutByHour()
        {
            var inStats = _context.Vehicles.GroupBy(v => v.TimeIn.Hour).Select(g => new
            {
                Hour = g.Key,
                VehiclesIn = g.Count(),
                VehiclesOut = 0
            });

            var outStats = _context.VehicleOuts.GroupBy(v => v.TimeOut.Hour).Select(g => new
            {
                Hour = g.Key,
                VehiclesIn = 0,
                VehiclesOut = g.Count()
            });

            var merged = inStats.Concat(outStats)
                .GroupBy(x => x.Hour)
                .Select(g => new
                {
                    Hour = g.Key,
                    VehiclesIn = g.Sum(x => x.VehiclesIn),
                    VehiclesOut = g.Sum(x => x.VehiclesOut)
                })
                .OrderBy(x => x.Hour)
                .ToList();

            return Json(merged);
        }

        private bool IsMotorcycle(Vehicle v)
        {
            var plate = v.LicensePlate.ToUpper();
            return plate.Contains("C") || plate.Contains("D") || plate.Contains("E") || plate.Contains("F");
        }

        private class OCRResult
        {
            public string Plate { get; set; } = string.Empty;
            public string[] Characters { get; set; }
            public string ImageBase64 { get; set; }
        }
        [HttpGet]
        public IActionResult GetRevenueStatsRange(DateTime from, DateTime to)
        {
            var stats = _context.VehicleOuts
                .Where(v => v.TimeOut.Date >= from.Date && v.TimeOut.Date <= to.Date)
                .GroupBy(v => v.TimeOut.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    RegularCustomerRevenue = g.Where(v => v.IsRegularCustomer).Sum(v => 150000), // giả định phí cố định
                    WalkInCustomerRevenue = g.Where(v => !v.IsRegularCustomer).Sum(v => v.Fee)
                })
                .OrderBy(x => x.Date)
                .ToList();

            return Json(stats);
        }

    }
}
