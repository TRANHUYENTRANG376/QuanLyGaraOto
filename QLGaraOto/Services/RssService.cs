using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace QLGaraOto.Services
{
    public class RssService
    {
        public static string TaoRSS()
        {
            string duongDanXML =
                XmlService.LayDuongDan("PhieuTiepNhan.xml");

            if (!File.Exists(duongDanXML))
            {
                throw new FileNotFoundException(
                    "Không tìm thấy file PhieuTiepNhan.xml"
                );
            }

            string thuMucBaoCao = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Reports"
            );

            if (!Directory.Exists(thuMucBaoCao))
            {
                Directory.CreateDirectory(thuMucBaoCao);
            }

            string duongDanRSS = Path.Combine(
                thuMucBaoCao,
                "RSS.xml"
            );

            XmlDocument doc = XmlService.DocXML("PhieuTiepNhan.xml");

            XmlWriterSettings caiDat = new XmlWriterSettings();
            caiDat.Encoding = new System.Text.UTF8Encoding(false);
            caiDat.Indent = true;

            using (XmlWriter writer = XmlWriter.Create(duongDanRSS, caiDat))
            {
                writer.WriteStartDocument();

                writer.WriteStartElement("rss");
                writer.WriteAttributeString("version", "2.0");

                writer.WriteStartElement("channel");

                writer.WriteElementString(
                    "title",
                    "Tin tức hoạt động Gara ô tô"
                );

                writer.WriteElementString(
                    "link",
                    "http://localhost/"
                );

                writer.WriteElementString(
                    "description",
                    "Thông tin về tình trạng tiếp nhận và xử lý xe tại gara."
                );

                writer.WriteElementString("language", "vi-VN");

                writer.WriteElementString(
                    "lastBuildDate",
                    DateTime.Now.ToUniversalTime().ToString("r")
                );

                XmlNodeList danhSachPhieu =
                    doc.SelectNodes(
                        "/DanhSachPhieu/PhieuTiepNhan"
                    );

                foreach (XmlNode node in danhSachPhieu)
                {
                    string maPhieu =
                        node.Attributes["MaPhieu"]?.Value ?? "";

                    string bienSo =
                        XmlService.DocGiaTri(node, "BienSo");

                    string trangThai =
                        XmlService.DocGiaTri(node, "TrangThaiXuLy");

                    string yeuCau =
                        XmlService.DocGiaTri(node, "YeuCauKhachHang");

                    string ngayTiepNhan =
                        XmlService.DocGiaTri(node, "NgayTiepNhan");

                    DateTime ngay;

                    if (!DateTime.TryParse(
                        ngayTiepNhan,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out ngay))
                    {
                        ngay = DateTime.Now;
                    }

                    writer.WriteStartElement("item");

                    writer.WriteElementString(
                        "title",
                        "Phiếu " + maPhieu + " - " + trangThai
                    );

                    writer.WriteElementString(
                        "description",
                        "Biển số xe: " + bienSo
                        + ". Yêu cầu: " + yeuCau
                        + ". Trạng thái xử lý: " + trangThai
                    );

                    writer.WriteElementString(
                        "pubDate",
                        ngay.ToUniversalTime().ToString("r")
                    );

                    writer.WriteStartElement("guid");
                    writer.WriteAttributeString("isPermaLink", "false");
                    writer.WriteString(maPhieu);
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
                writer.WriteEndElement();

                writer.WriteEndDocument();
            }

            return duongDanRSS;
        }

        public static void XuatRSS()
        {
            string duongDanRSS = TaoRSS();

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(duongDanRSS)
                {
                    UseShellExecute = true
                }
            );
        }
    }
}
