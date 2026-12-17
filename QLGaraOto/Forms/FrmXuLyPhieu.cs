using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Xml;
using QLGaraOto.Models;
using QLGaraOto.Services;
namespace QLGaraOto.Forms
{
    public partial class FrmXuLyPhieu : Form
    {
        private List<PhieuTiepNhan> danhSachPhieu = new List<PhieuTiepNhan>();
        private List<ChiTietPhieu> danhSachChiTiet = new List<ChiTietPhieu>();
        private List<DanhMuc> danhSachDanhMuc = new List<DanhMuc>();
        private List<XeLuaChon> danhSachXe = new List<XeLuaChon>();
        private List<KhachHangLuaChon> danhSachKhachHang = new List<KhachHangLuaChon>();
        private List<NhanVienLuaChon> danhSachNhanVien = new List<NhanVienLuaChon>();
        private class XeLuaChon
        {
            public string BienSo { get; set; }
            public string MaKH { get; set; }
        }

        private class KhachHangLuaChon
        {
            public string MaKH { get; set; }
            public string TenKH { get; set; }
        }

        private class NhanVienLuaChon
        {
            public string MaNV { get; set; }
            public string HoTen { get; set; }
        }

        private class HangHoaLuaChon
        {
            public string MaHang { get; set; }
            public string TenHang { get; set; }
            public string LoaiHang { get; set; }
            public string DonViTinh { get; set; }
            public decimal DonGia { get; set; }

            public override string ToString()
            {
                return TenHang;
            }
        }

        private class ChiTietHienThi
        {
            public string MaChiTiet { get; set; }
            public string MaHang { get; set; }
            public string TenHang { get; set; }
            public string LoaiHang { get; set; }
            public string DonViTinh { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public decimal ThanhTien { get; set; }
        }
        public FrmXuLyPhieu()
        {
            InitializeComponent();
            this.Load += FrmXuLyPhieu_Load;
            cboMaPhieu.SelectedIndexChanged += cboMaPhieu_SelectedIndexChanged;
            cboLoaiHang.SelectedIndexChanged += cboLoaiHang_SelectedIndexChanged;
            cboTenHang.SelectedIndexChanged += cboTenHang_SelectedIndexChanged;
            nudSoLuong.ValueChanged += nudSoLuong_ValueChanged;

            btnThemChiTiet.Click += btnThemChiTiet_Click;
            btnXoaChiTiet.Click += btnXoaChiTiet_Click;
            btnLuu.Click += btnLuu_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvChiTietPhieu.SelectionChanged += dgvChiTietPhieu_SelectionChanged;
        }
        private void FrmXuLyPhieu_Load(object sender, EventArgs e)
        {
            txtBienSo.ReadOnly = true;
            txtKhachHang.ReadOnly = true;
            txtTho.ReadOnly = true;
            txtYeuCau.ReadOnly = true;
            txtDonViTinh.ReadOnly = true;
            txtDonGia.ReadOnly = true;
            txtThanhTien.ReadOnly = true;
            txtTongTien.ReadOnly = true;

            nudSoLuong.Minimum = 1;
            nudSoLuong.Maximum = 1000;
            nudSoLuong.Value = 1;

            cboMaPhieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTenHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;

            cboLoaiHang.Items.Clear();
            cboLoaiHang.Items.Add("Dịch vụ");
            cboLoaiHang.Items.Add("Phụ tùng");
            cboLoaiHang.SelectedIndex = -1;


            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tiếp nhận");
            cboTrangThai.Items.Add("Chờ phân công");
            cboTrangThai.Items.Add("Đang xử lý");
            cboTrangThai.Items.Add("Hoàn thành");

            TaiDanhSachKhachHang();
            TaiDanhSachXe();
            TaiDanhSachNhanVien();
            TaiDanhSachDanhMuc();
            TaiDanhSachPhieu();
            TaiDanhSachChiTiet();

            cboMaPhieu.DataSource = null;
            cboMaPhieu.DataSource = danhSachPhieu;
            cboMaPhieu.DisplayMember = "MaPhieu";
            cboMaPhieu.ValueMember = "MaPhieu";

            if (cboMaPhieu.Items.Count > 0)
                cboMaPhieu.SelectedIndex = 0;

            HienThiChiTiet();
        }

        private void TaiDanhSachKhachHang()
        {
            danhSachKhachHang.Clear();

            XmlDocument doc = XmlService.DocXML("KhachHang.xml");
            XmlNodeList nodes =
                doc.SelectNodes("/DanhSachKhachHang/KhachHang");

            foreach (XmlNode node in nodes)
            {
                danhSachKhachHang.Add(new KhachHangLuaChon
                {
                    MaKH = XmlService.DocGiaTri(node, "MaKH"),
                    TenKH = XmlService.DocGiaTri(node, "TenKH")
                });
            }
        }

        private void TaiDanhSachXe()
        {
            danhSachXe.Clear();

            XmlDocument doc = XmlService.DocXML("Xe.xml");
            XmlNodeList nodes = doc.SelectNodes("/DanhSachXe/Xe");

            foreach (XmlNode node in nodes)
            {
                danhSachXe.Add(new XeLuaChon
                {
                    BienSo = XmlService.DocGiaTri(node, "BienSo"),
                    MaKH = XmlService.DocGiaTri(node, "MaKH")
                });
            }
        }

        private void TaiDanhSachNhanVien()
        {
            danhSachNhanVien.Clear();

            XmlDocument doc = XmlService.DocXML("NhanVien.xml");
            XmlNodeList nodes =
                doc.SelectNodes("/DanhSachNhanVien/NhanVien");

            foreach (XmlNode node in nodes)
            {
                danhSachNhanVien.Add(new NhanVienLuaChon
                {
                    MaNV = XmlService.DocGiaTri(node, "MaNV"),
                    HoTen = XmlService.DocGiaTri(node, "HoTen")
                });
            }
        }

        private void TaiDanhSachDanhMuc()
        {
            danhSachDanhMuc.Clear();

            XmlDocument doc = XmlService.DocXML("DanhMuc.xml");
            XmlNodeList nodes =
                doc.SelectNodes("/DanhSachDanhMuc/HangHoa");

            foreach (XmlNode node in nodes)
            {
                decimal donGia;
                decimal.TryParse(
                    XmlService.DocGiaTri(node, "DonGia"),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out donGia);

                int soLuong;
                int? tonKho = null;

                if (int.TryParse(
                    XmlService.DocGiaTri(node, "SoLuongTon"),
                    out soLuong))
                {
                    tonKho = soLuong;
                }

                danhSachDanhMuc.Add(new DanhMuc
                {
                    MaHang = node.Attributes["MaHang"]?.Value ?? "",
                    TenHang = XmlService.DocGiaTri(node, "TenHang"),
                    LoaiHang = XmlService.DocGiaTri(node, "LoaiHang"),
                    NhomDichVu = XmlService.DocGiaTri(node, "NhomDichVu"),
                    DonViTinh = XmlService.DocGiaTri(node, "DonViTinh"),
                    DonGia = donGia,
                    SoLuongTon = tonKho,
                    MoTa = XmlService.DocGiaTri(node, "MoTa")
                });
            }
        }

        private void TaiDanhSachPhieu()
        {
            danhSachPhieu.Clear();

            XmlDocument doc = XmlService.DocXML("PhieuTiepNhan.xml");
            XmlNodeList nodes =
                doc.SelectNodes("/DanhSachPhieu/PhieuTiepNhan");

            foreach (XmlNode node in nodes)
            {
                DateTime ngay;
                DateTime.TryParse(
                    XmlService.DocGiaTri(node, "NgayTiepNhan"),
                    out ngay);

                int soKm;
                int.TryParse(
                    XmlService.DocGiaTri(node, "SoKm"),
                    out soKm);

                danhSachPhieu.Add(new PhieuTiepNhan
                {
                    MaPhieu = node.Attributes["MaPhieu"]?.Value ?? "",
                    BienSo = XmlService.DocGiaTri(node, "BienSo"),
                    MaNVTiepNhan = XmlService.DocGiaTri(node, "MaNVTiepNhan"),
                    MaTho = XmlService.DocGiaTri(node, "MaTho"),
                    NgayTiepNhan = ngay,
                    SoKm = soKm,
                    TinhTrangXe = XmlService.DocGiaTri(node, "TinhTrangXe"),
                    YeuCauKhachHang = XmlService.DocGiaTri(node, "YeuCauKhachHang"),
                    GhiChu = XmlService.DocGiaTri(node, "GhiChu"),
                    TrangThaiXuLy = XmlService.DocGiaTri(node, "TrangThaiXuLy")
                });
            }
        }


        private void TaiDanhSachChiTiet()
        {
            danhSachChiTiet.Clear();

            XmlDocument doc = XmlService.DocXML("ChiTietPhieu.xml");

            XmlNodeList nodes = doc.SelectNodes("/DanhSachChiTiet/ChiTiet");

            foreach (XmlNode node in nodes)
            {
                ChiTietPhieu ct = new ChiTietPhieu();

                ct.MaChiTiet = node.Attributes["MaChiTiet"]?.Value ?? "";
                ct.MaPhieu = XmlService.DocGiaTri(node, "MaPhieu");
                ct.MaHang = XmlService.DocGiaTri(node, "MaHang");
                ct.LoaiHang = XmlService.DocGiaTri(node, "LoaiHang");

                int.TryParse(XmlService.DocGiaTri(node, "SoLuong"), out int soLuong);
                ct.SoLuong = soLuong;

                decimal.TryParse(XmlService.DocGiaTri(node, "DonGia"), out decimal donGia);
                ct.DonGia = donGia;

                danhSachChiTiet.Add(ct);
            }
        }

        private void cboMaPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaPhieu.SelectedItem == null) return;

            PhieuTiepNhan phieu =
                cboMaPhieu.SelectedItem as PhieuTiepNhan;

            if (phieu == null) return;

            txtBienSo.Text = phieu.BienSo;
            txtYeuCau.Text = phieu.YeuCauKhachHang;

            XeLuaChon xe =
                danhSachXe.FirstOrDefault(x => x.BienSo == phieu.BienSo);

            KhachHangLuaChon khachHang = xe == null ? null :
                danhSachKhachHang.FirstOrDefault(x => x.MaKH == xe.MaKH);

            txtKhachHang.Text =
                khachHang == null ? "" : khachHang.TenKH;

            NhanVienLuaChon tho =
                danhSachNhanVien.FirstOrDefault(x => x.MaNV == phieu.MaTho);

            txtTho.Text = tho == null ? "Chưa phân công" : tho.HoTen;

            if (cboTrangThai.Items.Contains(phieu.TrangThaiXuLy))
                cboTrangThai.SelectedItem = phieu.TrangThaiXuLy;
            else
                cboTrangThai.SelectedIndex = 0;

            HienThiChiTiet();
            CapNhatTongTien();
        }

        private void cboLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            string loai = cboLoaiHang.Text;

            var danhSach = danhSachDanhMuc
                .Where(x => x.LoaiHang == loai)
                .Select(x => new HangHoaLuaChon
                {
                    MaHang = x.MaHang,
                    TenHang = x.TenHang,
                    LoaiHang = x.LoaiHang,
                    DonViTinh = x.DonViTinh,
                    DonGia = x.DonGia
                })
                .ToList();

            cboTenHang.DataSource = null;
            cboTenHang.DataSource = danhSach;
            cboTenHang.DisplayMember = "TenHang";
            cboTenHang.ValueMember = "MaHang";

            if (danhSach.Count == 0)
            {
                txtDonViTinh.Clear();
                txtDonGia.Clear();
                txtThanhTien.Clear();
            }
        }

        private void cboTenHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            HangHoaLuaChon hang =
                cboTenHang.SelectedItem as HangHoaLuaChon;

            if (hang == null) return;

            txtDonViTinh.Text = hang.DonViTinh;
            txtDonGia.Text = hang.DonGia.ToString("N0");
            CapNhatThanhTien();
        }

        private void nudSoLuong_ValueChanged(object sender, EventArgs e)
        {
            CapNhatThanhTien();
        }

        private void CapNhatThanhTien()
        {
            HangHoaLuaChon hang =
                cboTenHang.SelectedItem as HangHoaLuaChon;

            if (hang == null) return;

            decimal thanhTien = hang.DonGia * nudSoLuong.Value;
            txtThanhTien.Text = thanhTien.ToString("N0");
        }

        private string TaoMaChiTiet()
        {
            int soLonNhat = 0;

            foreach (ChiTietPhieu item in danhSachChiTiet)
            {
                if (!string.IsNullOrEmpty(item.MaChiTiet) &&
                    item.MaChiTiet.StartsWith("CT"))
                {
                    int so;
                    if (int.TryParse(item.MaChiTiet.Substring(2), out so)
                        && so > soLonNhat)
                        soLonNhat = so;
                }
            }

            return "CT" + (soLonNhat + 1).ToString("D3");
        }


        private void HienThiChiTiet()
        {
            PhieuTiepNhan phieu = cboMaPhieu.SelectedItem as PhieuTiepNhan;

            if (phieu == null)
                return;

            string maPhieu = phieu.MaPhieu;

            var danhSachHienThi = danhSachChiTiet
                .Where(ct => ct.MaPhieu == maPhieu)
                .Select(ct => new
                {
                    ct.MaChiTiet,
                    ct.MaHang,
                    ct.LoaiHang,
                    ct.SoLuong,
                    ct.DonGia,
                    ct.ThanhTien
                })
                .ToList();

            dgvChiTietPhieu.AutoGenerateColumns = true;
            dgvChiTietPhieu.DataSource = null;
            dgvChiTietPhieu.DataSource = danhSachHienThi;

            decimal tongTien = danhSachHienThi.Sum(ct => ct.ThanhTien);
            txtTongTien.Text = tongTien.ToString("N0");
        }
        private void CapNhatTongTien()
        {
            if (cboMaPhieu.SelectedItem == null)
            {
                txtTongTien.Text = "0";
                return;
            }

            PhieuTiepNhan phieu =
                cboMaPhieu.SelectedItem as PhieuTiepNhan;

            decimal tongTien = danhSachChiTiet
                .Where(x => x.MaPhieu == phieu.MaPhieu)
                .Sum(x => x.ThanhTien);

            txtTongTien.Text = tongTien.ToString("N0");
        }

        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            if (cboMaPhieu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu tiếp nhận!");
                return;
            }

            PhieuTiepNhan phieu =
                cboMaPhieu.SelectedItem as PhieuTiepNhan;

            if (string.IsNullOrWhiteSpace(phieu.MaTho))
            {
                MessageBox.Show(
                    "Phiếu chưa được phân công thợ kỹ thuật!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            HangHoaLuaChon hang =
                cboTenHang.SelectedItem as HangHoaLuaChon;

            if (hang == null)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ hoặc phụ tùng!");
                return;
            }

            int soLuong = (int)nudSoLuong.Value;

            if (hang.LoaiHang == "Phụ tùng" &&
                hang.DonGia > 0)
            {
                DanhMuc danhMuc =
                    danhSachDanhMuc.FirstOrDefault(x => x.MaHang == hang.MaHang);

                if (danhMuc != null &&
                    danhMuc.SoLuongTon.HasValue &&
                    soLuong > danhMuc.SoLuongTon.Value)
                {
                    MessageBox.Show("Số lượng phụ tùng tồn kho không đủ!");
                    return;
                }
            }

            ChiTietPhieu chiTiet = new ChiTietPhieu
            {
                MaChiTiet = TaoMaChiTiet(),
                MaPhieu = phieu.MaPhieu,
                MaHang = hang.MaHang,
                LoaiHang = hang.LoaiHang,
                SoLuong = soLuong,
                DonGia = hang.DonGia
            };

            danhSachChiTiet.Add(chiTiet);

            HienThiChiTiet();
            MessageBox.Show("Đã thêm dịch vụ/phụ tùng vào phiếu!");
        }

        private void btnXoaChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvChiTietPhieu.CurrentRow == null ||
                dgvChiTietPhieu.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Vui lòng chọn chi tiết cần xóa!");
                return;
            }

            ChiTietHienThi dong =
                dgvChiTietPhieu.CurrentRow.DataBoundItem as ChiTietHienThi;

            if (dong == null) return;

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa chi tiết này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes) return;

            danhSachChiTiet.RemoveAll(
                x => x.MaChiTiet == dong.MaChiTiet);

            HienThiChiTiet();
        }


        private void LuuChiTietXML()
        {
            XmlDocument doc = new XmlDocument();

            XmlDeclaration declaration = doc.CreateXmlDeclaration("1.0", "utf-8", null);
            doc.AppendChild(declaration);

            XmlElement root = doc.CreateElement("DanhSachChiTiet");
            doc.AppendChild(root);

            foreach (ChiTietPhieu ct in danhSachChiTiet)
            {
                XmlElement node = doc.CreateElement("ChiTiet");
                node.SetAttribute("MaChiTiet", ct.MaChiTiet);

                XmlService.GanGiaTri(doc, node, "MaPhieu", ct.MaPhieu);
                XmlService.GanGiaTri(doc, node, "MaHang", ct.MaHang);
                XmlService.GanGiaTri(doc, node, "LoaiHang", ct.LoaiHang);
                XmlService.GanGiaTri(doc, node, "SoLuong", ct.SoLuong.ToString());
                XmlService.GanGiaTri(doc, node, "DonGia", ct.DonGia.ToString());

                root.AppendChild(node);
            }

            XmlService.LuuXML("ChiTietPhieu.xml", doc);
        }

        private void LuuTrangThaiPhieu()
        {
            PhieuTiepNhan phieu =
                cboMaPhieu.SelectedItem as PhieuTiepNhan;

            if (phieu == null) return;

            XmlDocument doc = XmlService.DocXML("PhieuTiepNhan.xml");

            XmlNode node = doc.SelectSingleNode(
                "/DanhSachPhieu/PhieuTiepNhan[@MaPhieu='" +
                phieu.MaPhieu + "']");

            if (node == null) return;

            XmlService.GanGiaTri(
                doc, node, "TrangThaiXuLy", cboTrangThai.Text);

            XmlService.LuuXML("PhieuTiepNhan.xml", doc);

            phieu.TrangThaiXuLy = cboTrangThai.Text;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboMaPhieu.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn phiếu tiếp nhận!");
                    return;
                }

                LuuChiTietXML();
                LuuTrangThaiPhieu();

                MessageBox.Show(
                    "Lưu chi tiết phiếu và trạng thái thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu dữ liệu:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDanhSachPhieu();
            TaiDanhSachChiTiet();

            cboMaPhieu.DataSource = null;
            cboMaPhieu.DataSource = danhSachPhieu;
            cboMaPhieu.DisplayMember = "MaPhieu";
            cboMaPhieu.ValueMember = "MaPhieu";

            if (cboMaPhieu.Items.Count > 0)
                cboMaPhieu.SelectedIndex = 0;

            cboLoaiHang.SelectedIndex = -1;
            cboTenHang.DataSource = null;
            txtDonViTinh.Clear();
            txtDonGia.Clear();
            txtThanhTien.Clear();

            nudSoLuong.Value = 1;

            HienThiChiTiet();
        }

        private void dgvChiTietPhieu_SelectionChanged(object sender, EventArgs e)
        {
            
        }
        private void btnSua_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void FrmXuLyPhieu_Load_1(object sender, EventArgs e)
        {

        }
    }
}
