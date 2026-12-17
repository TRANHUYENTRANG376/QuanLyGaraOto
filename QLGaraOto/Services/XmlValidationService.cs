using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;

namespace QLGaraOto.Services
{
    public class XmlValidationService
    {
        public static string KiemTraFile(string tenFileXML, string tenFileXSD)
        {
            string duongDanXML = XmlService.LayDuongDan(tenFileXML);
            string duongDanXSD = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "XSD",
                tenFileXSD
            );

            if (!File.Exists(duongDanXML))
                return "Không tìm thấy file XML: " + tenFileXML;

            if (!File.Exists(duongDanXSD))
                return "Không tìm thấy file XSD: " + tenFileXSD;

            List<string> loi = new List<string>();

            XmlReaderSettings caiDat = new XmlReaderSettings();
            caiDat.ValidationType = ValidationType.Schema;
            caiDat.Schemas.Add(null, duongDanXSD);
            caiDat.ValidationEventHandler += (sender, e) =>
            {
                loi.Add(e.Message);
            };

            try
            {
                using (XmlReader reader = XmlReader.Create(duongDanXML, caiDat))
                {
                    while (reader.Read())
                    {
                    }
                }

                if (loi.Count == 0)
                    return tenFileXML + ": Dữ liệu XML hợp lệ.";

                return tenFileXML + ": Dữ liệu XML không hợp lệ.\n"
                    + string.Join("\n", loi);
            }
            catch (Exception ex)
            {
                return tenFileXML + ": Không thể kiểm tra.\n" + ex.Message;
            }
        }

        public static string KiemTraTatCa()
        {
            string[,] danhSach =
            {
                { "NhanVien.xml", "NhanVien.xsd" },
                { "KhachHang.xml", "KhachHang.xsd" },
                { "Xe.xml", "Xe.xsd" },
                { "DanhMuc.xml", "DanhMuc.xsd" },
                { "PhieuTiepNhan.xml", "PhieuTiepNhan.xsd" },
                { "ChiTietPhieu.xml", "ChiTietPhieu.xsd" },
                { "HoaDon.xml", "HoaDon.xsd" }
            };

            List<string> ketQua = new List<string>();

            for (int i = 0; i < danhSach.GetLength(0); i++)
            {
                ketQua.Add(
                    KiemTraFile(danhSach[i, 0], danhSach[i, 1])
                );
            }

            return string.Join("\n\n", ketQua);
        }
    }
}
