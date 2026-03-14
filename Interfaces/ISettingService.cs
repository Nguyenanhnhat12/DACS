using System;
using System.Threading.Tasks;

namespace DACS.Interfaces
{
    public interface ISettingService
    {
        // --- Xe máy ---
        Task<int> GetMotoFeePerHourAsync();
        Task<int> GetMotoFeePerMonthAsync();
        Task<int> GetMotoOvernightFeeAsync();

        // --- Ô tô ---
        Task<int> GetCarFeePerHourAsync();
        Task<int> GetCarFeePerMonthAsync();
        Task<int> GetCarOvernightFeeAsync();

        // --- Tương thích cũ ---
        Task<int> GetMonthlyFeeAsync(); // Mặc định là xe máy
        Task<int> GetMonthlyFeeForVehicleTypeAsync(string vehicleType);

        // --- Thời gian ban đêm ---
        Task<TimeSpan> GetNightStartAsync();
        Task<TimeSpan> GetNightEndAsync();

        // --- Cập nhật đầy đủ (chuẩn mới) ---
        Task UpdateSettingAsync(
            decimal motoHour, decimal motoMonth,
            decimal carHour, decimal carMonth,
            decimal motoOvernight, decimal carOvernight,
            TimeSpan nightStart, TimeSpan nightEnd
        );

        // --- Các overload cũ để tránh lỗi nếu ViewModel chưa sửa ---
        Task UpdateSettingAsync(decimal motoHour, decimal motoMonth, decimal carHour, decimal carMonth);
        Task UpdateSettingAsync(decimal motoHour, decimal motoMonth, decimal carHour, decimal carMonth, decimal motoOvernight, decimal carOvernight);
        Task UpdateNightTimeAsync(TimeSpan nightStart, TimeSpan nightEnd);
    }
}
