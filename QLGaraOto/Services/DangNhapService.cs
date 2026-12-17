using System;
using System.Xml;
using QLGaraOto.Models;

namespace QLGaraOto.Services
{
    public class DangNhapService
    {
        public static NhanVien DangNhap(
            string tenDangNhap,
            string matKhau)
        {
            XmlDocument doc =
                XmlService.DocXML("NhanVien.xml");

            XmlNodeList danhSach =
                doc.SelectNodes(
                    "/DanhSachNhanVien/NhanVien"
                );

            foreach (XmlNode nutNhanVien in danhSach)
            {
                XmlNode taiKhoan =
                    nutNhanVien.SelectSingleNode("TaiKhoan");

                if (taiKhoan == null)
                {
                    continue;
                }

                string tenDN =
                    XmlService.DocGiaTri(
                        taiKhoan, "TenDangNhap"
                    );

                string matKhauXML =
                    XmlService.DocGiaTri(
                        taiKhoan, "MatKhau"
                    );

                string trangThai =
                    XmlService.DocGiaTri(
                        nutNhanVien, "TrangThai"
                    );

                if (tenDN == tenDangNhap &&
                    matKhauXML == matKhau &&
                    trangThai.ToLower() == "true")
                {
                    return new NhanVien
                    {
                        MaNV = XmlService.DocGiaTri(
                            nutNhanVien, "MaNV"
                        ),

                        HoTen = XmlService.DocGiaTri(
                            nutNhanVien, "HoTen"
                        ),

                        SDT = XmlService.DocGiaTri(
                            nutNhanVien, "SDT"
                        ),

                        DiaChi = XmlService.DocGiaTri(
                            nutNhanVien, "DiaChi"
                        ),

                        ChucVu = XmlService.DocGiaTri(
                            nutNhanVien, "ChucVu"
                        ),

                        TrangThai = true
                    };
                }
            }

            return null;
        }
    }
}
