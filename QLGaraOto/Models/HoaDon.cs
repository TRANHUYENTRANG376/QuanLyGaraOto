using System;

namespace QLGaraOto.Models
{
    public class HoaDon
    {
        public string MaHD { get; set; }
        public string MaPhieu { get; set; }
        public string MaNVLap { get; set; }
        public DateTime NgayLap { get; set; }
        public decimal TongTien { get; set; }
        public decimal DaThanhToan { get; set; }

        public decimal ConPhaiTra
        {
            get { return TongTien - DaThanhToan; }
        }

        public string TrangThaiThanhToan { get; set; }
        public string TrangThaiHoaDon { get; set; }
        public string LyDoHuy { get; set; }
    }
}