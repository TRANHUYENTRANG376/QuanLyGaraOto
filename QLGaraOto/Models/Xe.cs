using System;

namespace QLGaraOto.Models
{
    public class Xe
    {
        public string BienSo { get; set; }
        public string MaKH { get; set; }
        public string HangXe { get; set; }
        public string DongXe { get; set; }
        public int NamSX { get; set; }
        public int SoKmHienTai { get; set; }
        public DateTime? NgayBaoDuongTiepTheo { get; set; }
        public int? KmBaoDuongTiepTheo { get; set; }
    }
}