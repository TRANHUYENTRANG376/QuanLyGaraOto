using System;
using System.IO;
using System.Text;
using System.Xml;

namespace QLGaraOto.Services
{
    public class XmlService
    {
        private static string ThuMucDuLieu
        {
            get
            {
                return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Data"
                );
            }
        }

        public static string LayDuongDan(string tenFile)
        {
            return Path.Combine(ThuMucDuLieu, tenFile);
        }

        public static void KhoiTaoDuLieu()
        {
            if (!Directory.Exists(ThuMucDuLieu))
            {
                Directory.CreateDirectory(ThuMucDuLieu);
            }

            TaoFileNeuChuaCo("NhanVien.xml", "DanhSachNhanVien");
            TaoFileNeuChuaCo("KhachHang.xml", "DanhSachKhachHang");
            TaoFileNeuChuaCo("Xe.xml", "DanhSachXe");
            TaoFileNeuChuaCo("DanhMuc.xml", "DanhSachDanhMuc");
            TaoFileNeuChuaCo("PhieuTiepNhan.xml", "DanhSachPhieu");
            TaoFileNeuChuaCo("ChiTietPhieu.xml", "DanhSachChiTiet");
            TaoFileNeuChuaCo("HoaDon.xml", "DanhSachHoaDon");
        }

        private static void TaoFileNeuChuaCo(
            string tenFile, string tenNutGoc)
        {
            string duongDan = LayDuongDan(tenFile);

            if (!File.Exists(duongDan))
            {
                XmlDocument doc = new XmlDocument();

                XmlDeclaration khaiBao =
                    doc.CreateXmlDeclaration("1.0", "utf-8", null);

                doc.AppendChild(khaiBao);
                doc.AppendChild(doc.CreateElement(tenNutGoc));

                LuuXML(tenFile, doc);
            }
        }

        public static XmlDocument DocXML(string tenFile)
        {
            string duongDan = LayDuongDan(tenFile);

            if (!File.Exists(duongDan))
            {
                throw new FileNotFoundException(
                    "Không tìm thấy file XML: " + tenFile
                );
            }

            XmlDocument doc = new XmlDocument();
            doc.Load(duongDan);

            return doc;
        }

        public static void LuuXML(
            string tenFile, XmlDocument doc)
        {
            string duongDan = LayDuongDan(tenFile);

            if (!Directory.Exists(ThuMucDuLieu))
            {
                Directory.CreateDirectory(ThuMucDuLieu);
            }

            XmlWriterSettings caiDat = new XmlWriterSettings();
            caiDat.Encoding = new UTF8Encoding(false);
            caiDat.Indent = true;

            using (XmlWriter writer =
                XmlWriter.Create(duongDan, caiDat))
            {
                doc.Save(writer);
            }
        }

        public static string DocGiaTri(
            XmlNode nutCha, string tenNutCon)
        {
            XmlNode nutCon = nutCha.SelectSingleNode(tenNutCon);

            if (nutCon == null)
            {
                return "";
            }

            return nutCon.InnerText;
        }

        public static void GanGiaTri(
            XmlDocument doc,
            XmlNode nutCha,
            string tenNutCon,
            string giaTri)
        {
            XmlNode nutCon = nutCha.SelectSingleNode(tenNutCon);

            if (nutCon == null)
            {
                nutCon = doc.CreateElement(tenNutCon);
                nutCha.AppendChild(nutCon);
            }

            nutCon.InnerText = giaTri ?? "";
        }

        public static XmlElement TaoNut(
            XmlDocument doc,
            string tenNut,
            string giaTri)
        {
            XmlElement nut = doc.CreateElement(tenNut);
            nut.InnerText = giaTri ?? "";

            return nut;
        }
    }
}
