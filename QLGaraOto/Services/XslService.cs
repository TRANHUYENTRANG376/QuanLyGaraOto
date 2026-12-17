using System;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Xsl;

namespace QLGaraOto.Services
{
    public class XslService
    {
        public static void XuatHTML(string tenFileXML, string tenFileXSLT)
        {
            string duongDanXML = XmlService.LayDuongDan(tenFileXML);

            string thuMucXSLT = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "XSLT"
            );

            string duongDanXSLT = Path.Combine(thuMucXSLT, tenFileXSLT);

            string thuMucBaoCao = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Reports"
            );

            if (!File.Exists(duongDanXML))
                throw new FileNotFoundException(
                    "Không tìm thấy file XML: " + tenFileXML
                );

            if (!File.Exists(duongDanXSLT))
                throw new FileNotFoundException(
                    "Không tìm thấy file XSLT: " + tenFileXSLT
                );

            if (!Directory.Exists(thuMucBaoCao))
                Directory.CreateDirectory(thuMucBaoCao);

            string tenFileHTML = Path.GetFileNameWithoutExtension(tenFileXSLT) + ".html";
            string duongDanHTML = Path.Combine(thuMucBaoCao, tenFileHTML);

            XslCompiledTransform boChuyenDoi = new XslCompiledTransform();
            boChuyenDoi.Load(duongDanXSLT);

            XmlWriterSettings caiDat = boChuyenDoi.OutputSettings.Clone();
            caiDat.Encoding = System.Text.Encoding.UTF8;
            caiDat.Indent = true;

            using (XmlWriter writer = XmlWriter.Create(duongDanHTML, caiDat))
            {
                boChuyenDoi.Transform(duongDanXML, writer);
            }

            Process.Start(new ProcessStartInfo(duongDanHTML)
            {
                UseShellExecute = true
            });
        }
    }
}
