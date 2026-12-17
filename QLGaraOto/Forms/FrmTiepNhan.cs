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
    public partial class FrmTiepNhan : Form
    {
        private NhanVien nhanVienDangNhap;
        private List<PhieuTiepNhan> danhSachPhieu = new List<PhieuTiepNhan>();
        private List<XeLuaChon> danhSachXe = new List<XeLuaChon>();
        private List<NhanVienLuaChon> danhSachTho = new List<NhanVienLuaChon>();
        private List<KhachHangLuaChon> danhSachKhachHang = new List<KhachHangLuaChon>();
        private class XeLuaChon
        {
            public string BienSo { get; set; }
            public string MaKH { get; set; }

            public override string ToString()
            {
                return BienSo;
            }
        }

        private class NhanVienLuaChon
        {
            public string MaNV { get; set; }
            public string HoTen { get; set; }

            public override string ToString()
            {
                return HoTen;
            }
        }

        private class KhachHangLuaChon
        {
            public string MaKH { get; set; }
            public string TenKH { get; set; }
        }

        private class PhieuHienThi
        {
            public string MaPhieu { get; set; }
            public string BienSo { get; set; }
            public string KhachHang { get; set; }
            public string NgayTiepNhan { get; set; }
            public int SoKm { get; set; }
            public string ThoKyThuat { get; set; }
            public string TrangThaiXuLy { get; set; }
        }
        public FrmTiepNhan()
        {
            InitializeComponent();
            this.Load += FrmTiepNhan_Load;
            cboBienSo.SelectedIndexChanged += cboBienSo_SelectedIndexChanged;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvPhieuTiepNhan.SelectionChanged += dgvPhieuTiepNhan_SelectionChanged;
        }
        public FrmTiepNhan(NhanVien nhanVien) : this()
        {
            nhanVienDangNhap = nhanVien;
        }

        private void TaiDanhSachKhachHang()
        {
            danhSachKhachHang.Clear();

            XmlDocument doc = XmlService.DocXML("KhachHang.xml");
            XmlNodeList nodes = doc.SelectNodes("/DanhSachKhachHang/KhachHang");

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
                    BienSo = node.Attributes["BienSo"]?.Value ?? "",
                    MaKH = XmlService.DocGiaTri(node, "MaKH")
                });
            }

            cboBienSo.DataSource = null;
            cboBienSo.DisplayMember = "BienSo";
            cboBienSo.ValueMember = "BienSo";
            cboBienSo.DataSource = danhSachXe;

            if (cboBienSo.Items.Count > 0)
                cboBienSo.SelectedIndex = 0;
        }


        private void TaiDanhSachTho()
        {
            danhSachTho.Clear();

            XmlDocument doc = XmlService.DocXML("NhanVien.xml");
            XmlNodeList nodes = doc.SelectNodes("/DanhSachNhanVien/NhanVien");

            foreach (XmlNode node in nodes)
            {
                string chucVu = XmlService.DocGiaTri(node, "ChucVu");
                string trangThai = XmlService.DocGiaTri(node, "TrangThai");

                bool dangHoatDong =
                    trangThai == "True" ||
                    trangThai == "true" ||
                    trangThai == "1";

                if (chucVu == "Thợ kỹ thuật" && dangHoatDong)
                {
                    danhSachTho.Add(new NhanVienLuaChon
                    {
                        MaNV = XmlService.DocGiaTri(node, "MaNV"),
                        HoTen = XmlService.DocGiaTri(node, "HoTen")
                    });
                }
            }

            cboTho.DataSource = null;
            cboTho.DataSource = danhSachTho;
            cboTho.DisplayMember = "HoTen";
            cboTho.ValueMember = "MaNV";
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
        private string TaoMaPhieu()
        {
            int soLonNhat = 0;

            foreach (PhieuTiepNhan item in danhSachPhieu)
            {
                string ma = item.MaPhieu;

                if (!string.IsNullOrEmpty(ma) && ma.StartsWith("MP"))
                {
                    int so;
                    if (int.TryParse(ma.Substring(2), out so) && so > soLonNhat)
                        soLonNhat = so;
                }
            }

            return "MP" + (soLonNhat + 1).ToString("D3");
        }

        private void cboBienSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboBienSo.SelectedItem == null)
            {
                txtKhachHang.Clear();
                return;
            }

            XeLuaChon xe = cboBienSo.SelectedItem as XeLuaChon;

            if (xe == null) return;

            KhachHangLuaChon khachHang =
                danhSachKhachHang.FirstOrDefault(x => x.MaKH == xe.MaKH);

            txtKhachHang.Text =
                khachHang != null ? khachHang.TenKH : "Không tìm thấy khách hàng";
        }

        private void HienThiDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            var ketQua = danhSachPhieu
                .Where(p =>
                    p.MaPhieu.ToLower().Contains(tuKhoa) ||
                    p.BienSo.ToLower().Contains(tuKhoa))
                .Select(p => new PhieuHienThi
                {
                    MaPhieu = p.MaPhieu,
                    BienSo = p.BienSo,
                    KhachHang = LayTenKhachHangTheoBienSo(p.BienSo),
                    NgayTiepNhan = p.NgayTiepNhan.ToString("dd/MM/yyyy"),
                    SoKm = p.SoKm,
                    ThoKyThuat = LayTenTho(p.MaTho),
                    TrangThaiXuLy = p.TrangThaiXuLy
                })
                .ToList();

            dgvPhieuTiepNhan.DataSource = null;
            dgvPhieuTiepNhan.AutoGenerateColumns = true;
            dgvPhieuTiepNhan.DataSource = ketQua;

            dgvPhieuTiepNhan.ReadOnly = true;
            dgvPhieuTiepNhan.AllowUserToAddRows = false;
            dgvPhieuTiepNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuTiepNhan.MultiSelect = false;
            dgvPhieuTiepNhan.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private string LayTenKhachHangTheoBienSo(string bienSo)
        {
            XeLuaChon xe = danhSachXe.FirstOrDefault(x => x.BienSo == bienSo);

            if (xe == null) return "";

            KhachHangLuaChon kh =
                danhSachKhachHang.FirstOrDefault(x => x.MaKH == xe.MaKH);

            return kh != null ? kh.TenKH : "";
        }

        private string LayTenTho(string maTho)
        {
            NhanVienLuaChon tho =
                danhSachTho.FirstOrDefault(x => x.MaNV == maTho);

            return tho != null ? tho.HoTen : "";
        }


        private void LuuDanhSachXML()
        {
            XmlDocument doc = XmlService.DocXML("PhieuTiepNhan.xml");
            XmlElement nutGoc = doc.DocumentElement;

            nutGoc.RemoveAll();

            foreach (PhieuTiepNhan item in danhSachPhieu)
            {
                XmlElement nut = doc.CreateElement("PhieuTiepNhan");

                nut.SetAttribute("MaPhieu", item.MaPhieu);

                XmlService.GanGiaTri(doc, nut, "BienSo", item.BienSo);
                XmlService.GanGiaTri(doc, nut, "MaNVTiepNhan", item.MaNVTiepNhan);
                XmlService.GanGiaTri(doc, nut, "MaTho", item.MaTho);

                XmlService.GanGiaTri(
                    doc, nut, "NgayTiepNhan",
                    item.NgayTiepNhan.ToString("yyyy-MM-ddTHH:mm:ss"));

                XmlService.GanGiaTri(doc, nut, "SoKm", item.SoKm.ToString());
                XmlService.GanGiaTri(doc, nut, "TinhTrangXe", item.TinhTrangXe);
                XmlService.GanGiaTri(doc, nut, "YeuCauKhachHang", item.YeuCauKhachHang);
                XmlService.GanGiaTri(doc, nut, "GhiChu", item.GhiChu);
                XmlService.GanGiaTri(doc, nut, "TrangThaiXuLy", item.TrangThaiXuLy);

                nutGoc.AppendChild(nut);
            }

            XmlService.LuuXML("PhieuTiepNhan.xml", doc);
        }


        private bool KiemTraDuLieu()
        {
            if (cboBienSo.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn xe cần tiếp nhận!");
                cboBienSo.Focus();
                return false;
            }

            if (cboTho.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng phân công thợ kỹ thuật!");
                cboTho.Focus();
                return false;
            }

            if (nudSoKm.Value < 0)
            {
                MessageBox.Show("Số km không hợp lệ!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTinhTrangXe.Text))
            {
                MessageBox.Show("Vui lòng nhập tình trạng xe!");
                txtTinhTrangXe.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtYeuCau.Text))
            {
                MessageBox.Show("Vui lòng nhập yêu cầu của khách hàng!");
                txtYeuCau.Focus();
                return false;
            }

            return true;
        }

        private PhieuTiepNhan LayThongTinTuForm()
        {
            XeLuaChon xe = cboBienSo.SelectedItem as XeLuaChon;
            NhanVienLuaChon tho = cboTho.SelectedItem as NhanVienLuaChon;

            return new PhieuTiepNhan
            {
                MaPhieu = txtMaPhieu.Text.Trim(),
                BienSo = xe.BienSo,
                MaNVTiepNhan = nhanVienDangNhap != null
                    ? nhanVienDangNhap.MaNV : "",
                MaTho = tho.MaNV,
                NgayTiepNhan = dtpNgayTiepNhan.Value.Date,
                SoKm = (int)nudSoKm.Value,
                TinhTrangXe = txtTinhTrangXe.Text.Trim(),
                YeuCauKhachHang = txtYeuCau.Text.Trim(),
                GhiChu = txtGhiChu.Text.Trim(),
                TrangThaiXuLy = cboTrangThai.Text
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            PhieuTiepNhan item = LayThongTinTuForm();

            if (danhSachPhieu.Any(x => x.MaPhieu == item.MaPhieu))
            {
                MessageBox.Show("Mã phiếu đã tồn tại!");
                return;
            }

            danhSachPhieu.Add(item);
            LuuDanhSachXML();

            MessageBox.Show("Tiếp nhận xe thành công!",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            TaiDanhSachPhieu();
            HienThiDanhSach();
            LamMoiForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhieu.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu cần cập nhật!");
                return;
            }

            if (!KiemTraDuLieu()) return;

            PhieuTiepNhan item =
                danhSachPhieu.FirstOrDefault(x => x.MaPhieu == txtMaPhieu.Text);

            if (item == null)
            {
                MessageBox.Show("Không tìm thấy phiếu tiếp nhận!");
                return;
            }

            XeLuaChon xe = cboBienSo.SelectedItem as XeLuaChon;
            NhanVienLuaChon tho = cboTho.SelectedItem as NhanVienLuaChon;

            item.BienSo = xe.BienSo;
            item.MaTho = tho.MaNV;
            item.NgayTiepNhan = dtpNgayTiepNhan.Value.Date;
            item.SoKm = (int)nudSoKm.Value;
            item.TinhTrangXe = txtTinhTrangXe.Text.Trim();
            item.YeuCauKhachHang = txtYeuCau.Text.Trim();
            item.GhiChu = txtGhiChu.Text.Trim();
            item.TrangThaiXuLy = cboTrangThai.Text;

            LuuDanhSachXML();

            MessageBox.Show("Cập nhật phiếu thành công!");
            TaiDanhSachPhieu();
            HienThiDanhSach();
            LamMoiForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhieu.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu cần xóa!");
                return;
            }

            string maPhieu = txtMaPhieu.Text;

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phiếu " + maPhieu + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes) return;

            XmlDocument docChiTiet = XmlService.DocXML("ChiTietPhieu.xml");
            XmlNodeList chiTiet = docChiTiet.SelectNodes(
                "//*[MaPhieu='" + maPhieu + "']");

            if (chiTiet != null && chiTiet.Count > 0)
            {
                MessageBox.Show(
                    "Phiếu đã có chi tiết dịch vụ hoặc phụ tùng. Không thể xóa!",
                    "Không thể xóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            danhSachPhieu.RemoveAll(x => x.MaPhieu == maPhieu);
            LuuDanhSachXML();

            MessageBox.Show("Xóa phiếu thành công!");
            TaiDanhSachPhieu();
            HienThiDanhSach();
            LamMoiForm();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            txtMaPhieu.Text = TaoMaPhieu();
            dtpNgayTiepNhan.Value = DateTime.Today;

            if (cboBienSo.Items.Count > 0)
                cboBienSo.SelectedIndex = 0;

            if (cboTho.Items.Count > 0)
                cboTho.SelectedIndex = 0;

            nudSoKm.Value = 0;
            txtTinhTrangXe.Clear();
            txtYeuCau.Clear();
            txtGhiChu.Clear();

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            dgvPhieuTiepNhan.ClearSelection();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        private void dgvPhieuTiepNhan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhieuTiepNhan.CurrentRow == null ||
                dgvPhieuTiepNhan.CurrentRow.DataBoundItem == null)
                return;

            PhieuHienThi dong =
                dgvPhieuTiepNhan.CurrentRow.DataBoundItem as PhieuHienThi;

            if (dong == null) return;

            PhieuTiepNhan item =
                danhSachPhieu.FirstOrDefault(x => x.MaPhieu == dong.MaPhieu);

            if (item == null) return;

            txtMaPhieu.Text = item.MaPhieu;
            dtpNgayTiepNhan.Value = item.NgayTiepNhan;
            cboBienSo.SelectedValue = item.BienSo;
            cboTho.SelectedValue = item.MaTho;

            nudSoKm.Value = Math.Min(
                nudSoKm.Maximum,
                Math.Max(nudSoKm.Minimum, item.SoKm));

            txtTinhTrangXe.Text = item.TinhTrangXe;
            txtYeuCau.Text = item.YeuCauKhachHang;
            txtGhiChu.Text = item.GhiChu;

            if (cboTrangThai.Items.Contains(item.TrangThaiXuLy))
                cboTrangThai.SelectedItem = item.TrangThaiXuLy;
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmTiepNhan_Load(object sender, EventArgs e)
        {
            dtpNgayTiepNhan.Value = DateTime.Today;

            nudSoKm.Minimum = 0;
            nudSoKm.Maximum = 1000000;

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tiếp nhận");
            cboTrangThai.Items.Add("Đang xử lý");
            cboTrangThai.Items.Add("Hoàn thành");
            cboTrangThai.SelectedIndex = 0;

            TaiDanhSachKhachHang();
            TaiDanhSachXe();
            TaiDanhSachTho();
            TaiDanhSachPhieu();

            txtMaPhieu.Text = TaoMaPhieu();
            HienThiDanhSach();
        }

        private void dgvPhieuTiepNhan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
