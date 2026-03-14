using DACS.Models;
using DACS.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace DACS.Services
{
    public class SettingService : ISettingService
    {
        private readonly ApplicationDbContext _context;

        public SettingService(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<int> GetValueAsync(string key, int defaultValue)
        {
            var setting = await _context.Settings.FirstOrDefaultAsync(s => s.Key == key);
            return int.TryParse(setting?.Value, out var fee) ? fee : defaultValue;
        }

        private async Task<TimeSpan> GetTimeSpanAsync(string key, TimeSpan defaultValue)
        {
            var setting = await _context.Settings.FirstOrDefaultAsync(s => s.Key == key);
            return TimeSpan.TryParse(setting?.Value, out var time) ? time : defaultValue;
        }

        public async Task<int> GetCarFeePerHourAsync() => await GetValueAsync("CarFeePerHour", 50000);
        public async Task<int> GetCarFeePerMonthAsync() => await GetValueAsync("CarFeePerMonth", 300000);
        public async Task<int> GetCarOvernightFeeAsync() => await GetValueAsync("CarOvernightFee", 100000);

        public async Task<int> GetMotoFeePerHourAsync() => await GetValueAsync("MotoFeePerHour", 3000);
        public async Task<int> GetMotoFeePerMonthAsync() => await GetValueAsync("MotoFeePerMonth", 150000);
        public async Task<int> GetMotoOvernightFeeAsync() => await GetValueAsync("MotoOvernightFee", 30000);

        public async Task<int> GetMonthlyFeeAsync() => await GetMotoFeePerMonthAsync();

        public async Task<int> GetMonthlyFeeForVehicleTypeAsync(string vehicleType)
        {
            return vehicleType == "Ô tô"
                ? await GetCarFeePerMonthAsync()
                : await GetMotoFeePerMonthAsync();
        }

        private async Task UpdateOrAddSetting(string key, string value)
        {
            var setting = await _context.Settings.FirstOrDefaultAsync(s => s.Key == key);
            if (setting != null)
            {
                setting.Value = value;
            }
            else
            {
                _context.Settings.Add(new Setting { Key = key, Value = value });
            }
        }

        public async Task UpdateSettingAsync(decimal motoHour, decimal motoMonth, decimal carHour, decimal carMonth, decimal motoOvernight, decimal carOvernight)
        {
            await UpdateOrAddSetting("MotoFeePerHour", motoHour.ToString());
            await UpdateOrAddSetting("MotoFeePerMonth", motoMonth.ToString());
            await UpdateOrAddSetting("CarFeePerHour", carHour.ToString());
            await UpdateOrAddSetting("CarFeePerMonth", carMonth.ToString());
            await UpdateOrAddSetting("MotoOvernightFee", motoOvernight.ToString());
            await UpdateOrAddSetting("CarOvernightFee", carOvernight.ToString());
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSettingAsync(decimal motoHour, decimal motoMonth, decimal carHour, decimal carMonth)
        {
            await UpdateSettingAsync(motoHour, motoMonth, carHour, carMonth, 30000, 100000);
        }

        public async Task<TimeSpan> GetNightStartAsync() => await GetTimeSpanAsync("NightStart", new TimeSpan(22, 0, 0));
        public async Task<TimeSpan> GetNightEndAsync() => await GetTimeSpanAsync("NightEnd", new TimeSpan(6, 0, 0));

        public async Task UpdateNightTimeAsync(TimeSpan nightStart, TimeSpan nightEnd)
        {
            await UpdateOrAddSetting("NightStart", nightStart.ToString(@"hh\:mm"));
            await UpdateOrAddSetting("NightEnd", nightEnd.ToString(@"hh\:mm"));

            await _context.SaveChangesAsync();
        }

        public async Task<Setting> LoadSettingViewModelAsync()
        {
            return new Setting
            {
                CarFeePerHour = await GetCarFeePerHourAsync(),
                CarFeePerMonth = await GetCarFeePerMonthAsync(),
                CarOvernightFee = await GetCarOvernightFeeAsync(),
                MotoFeePerHour = await GetMotoFeePerHourAsync(),
                MotoFeePerMonth = await GetMotoFeePerMonthAsync(),
                MotoOvernightFee = await GetMotoOvernightFeeAsync(),
                NightStart = await GetNightStartAsync(),
                NightEnd = await GetNightEndAsync()
            };
        }

        public Task UpdateSettingAsync(decimal motoHour, decimal motoMonth, decimal carHour, decimal carMonth, decimal motoOvernight, decimal carOvernight, TimeSpan nightStart, TimeSpan nightEnd)
        {
            throw new NotImplementedException();
        }
    }
}
