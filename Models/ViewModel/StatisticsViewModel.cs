namespace DACS.Models.ViewModel
{
    public class StatisticsViewModel
    {
        public int SoXeMayKhachQuen { get; set; }
        public int SoOtoKhachQuen { get; set; }

        public List<string> NgayThang { get; set; } = new();
        public List<int> XeVaoTheoNgay { get; set; } = new();
        public List<int> XeRaTheoNgay { get; set; } = new();

        public List<double> DoanhThuKhachQuen { get; set; } = new();
        public List<double> DoanhThuVangLai { get; set; } = new();

        public List<string> GioTrongNgay { get; set; } = new();
        public List<int> XeVaoTheoGio { get; set; } = new();
        public List<int> XeRaTheoGio { get; set; } = new();
    }

}
