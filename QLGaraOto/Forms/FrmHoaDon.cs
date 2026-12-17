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
    public partial class FrmHoaDon : Form
    {
        private NhanVien nhanVienDangNhap;

        private List<HoaDon> danhSachHoaDon = new List<HoaDon>();
        private List<PhieuTiepNhan> danhSachPhieu = new List<PhieuTiepNhan>();
        private List<ChiTietPhieu> danhSachChiTiet = new List<ChiTietPhieu>();

        private bool dangThem = false;
        private bool dangSua = false;

        public FrmHoaDon(NhanVien nhanVien)
        {
            InitializeComponent();
            nhanVienDangNhap = nhanVien;

            GanSuKien();
        }
        public FrmHoaDon() : this(null)
        {
        }

        private void GanSuKien()
        {
            Load += FrmHoaDon_Load;

            tsbThem.Click += tsbThem_Click;
            tsbSua.Click += tsbSua_Click;
            tsbXoa.Click += tsbXoa_Click;
            tsbLuu.Click += tsbLuu_Click;
            tsbLamMoi.Click += tsbLamMoi_Click;

            cboMaPhieu.SelectedIndexChanged += cboMaPhieu_SelectedIndexChanged;
            nudDaThanhToan.ValueChanged += nudDaThanhToan_ValueChanged;
            dgvHoaDon.CellClick += dgvHoaDon_CellClick;
        }

        private void FrmHoaDon_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();

            TaiDanhSachPhieu();
            TaiDanhSachChiTiet();
            TaiDanhSachHoaDon();

            txtNhanVien.Text = nhanVienDangNhap?.HoTen ?? "";

            txtMaHD.ReadOnly = true;
            txtNhanVien.ReadOnly = true;
            txtBienSo.ReadOnly = true;
            txtKhachHang.ReadOnly = true;
            txtTongTien.ReadOnly = true;
            txtConPhaiTra.ReadOnly = true;

            dgvChiTietHoaDon.ReadOnly = true;
            dgvHoaDon.ReadOnly = true;

            DatTrangThai(false);

            HienThiDanhSachHoaDon();
            LamMoiThongTin();
        }

        private void KhoiTaoComboBox()
        {
            cboMaPhieu.DropDownStyle = ComboBoxStyle.DropDownList;

            cboTrangThaiThanhToan.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboTrangThaiThanhToan.Items.Clear();
            cboTrangThaiThanhToan.Items.Add("Chưa thanh toán");
            cboTrangThaiThanhToan.Items.Add("Thanh toán một phần");
            cboTrangThaiThanhToan.Items.Add("Đã thanh toán");

            cboTrangThaiThanhToan.Enabled = false;

            nudDaThanhToan.Minimum = 0;
            nudDaThanhToan.Maximum = 1000000000;
            nudDaThanhToan.DecimalPlaces = 0;
            nudDaThanhToan.ThousandsSeparator = true;
        }

        private void TaiDanhSachPhieu()
        {
            danhSachPhieu.Clear();

            XmlDocument doc = XmlService.DocXML("PhieuTiepNhan.xml");

            XmlNodeList nodes =
                doc.SelectNodes("/DanhSachPhieu/PhieuTiepNhan");

            foreach (XmlNode node in nodes)
            {
                PhieuTiepNhan p = new PhieuTiepNhan();

                p.MaPhieu = node.Attributes["MaPhieu"]?.Value ?? "";
                p.BienSo = XmlService.DocGiaTri(node, "BienSo");
                p.MaNVTiepNhan = XmlService.DocGiaTri(node, "MaNVTiepNhan");
                p.MaTho = XmlService.DocGiaTri(node, "MaTho");

                DateTime.TryParse(
                    XmlService.DocGiaTri(node, "NgayTiepNhan"),
                    out DateTime ngay);

                p.NgayTiepNhan = ngay;

                int.TryParse(
                    XmlService.DocGiaTri(node, "SoKm"),
                    out int soKm);

                p.SoKm = soKm;
                p.TinhTrangXe = XmlService.DocGiaTri(node, "TinhTrangXe");
                p.YeuCauKhachHang = XmlService.DocGiaTri(node, "YeuCauKhachHang");
                p.GhiChu = XmlService.DocGiaTri(node, "GhiChu");
                p.TrangThaiXuLy = XmlService.DocGiaTri(node, "TrangThaiXuLy");

                danhSachPhieu.Add(p);
            }

            cboMaPhieu.DataSource = null;
            cboMaPhieu.DataSource = danhSachPhieu;
            cboMaPhieu.DisplayMember = "MaPhieu";
            cboMaPhieu.ValueMember = "MaPhieu";
            cboMaPhieu.SelectedIndex = -1;
        }

        private void TaiDanhSachChiTiet()
        {
            danhSachChiTiet.Clear();

            XmlDocument doc = XmlService.DocXML("ChiTietPhieu.xml");

            XmlNodeList nodes =
                doc.SelectNodes("/DanhSachChiTiet/ChiTiet");

            foreach (XmlNode node in nodes)
            {
                ChiTietPhieu ct = new ChiTietPhieu();

                ct.MaChiTiet = node.Attributes["MaChiTiet"]?.Value ?? "";
                ct.MaPhieu = XmlService.DocGiaTri(node, "MaPhieu");
                ct.MaHang = XmlService.DocGiaTri(node, "MaHang");
                ct.LoaiHang = XmlService.DocGiaTri(node, "LoaiHang");

                int.TryParse(
                    XmlService.DocGiaTri(node, "SoLuong"),
                    out int soLuong);

                decimal.TryParse(
                    XmlService.DocGiaTri(node, "DonGia"),
                    out decimal donGia);

                ct.SoLuong = soLuong;
                ct.DonGia = donGia;

                danhSachChiTiet.Add(ct);
            }
        }

        private void TaiDanhSachHoaDon()
        {
            danhSachHoaDon.Clear();

            XmlDocument doc = XmlService.DocXML("HoaDon.xml");

            XmlNodeList nodes =
                doc.SelectNodes("/DanhSachHoaDon/HoaDon");

            foreach (XmlNode node in nodes)
            {
                HoaDon hd = new HoaDon();

                hd.MaHD = node.Attributes["MaHD"]?.Value ?? "";
                hd.MaPhieu = XmlService.DocGiaTri(node, "MaPhieu");
                hd.MaNVLap = XmlService.DocGiaTri(node, "MaNVLap");

                DateTime.TryParse(
                    XmlService.DocGiaTri(node, "NgayLap"),
                    out DateTime ngayLap);

                hd.NgayLap = ngayLap;

                decimal.TryParse(
                    XmlService.DocGiaTri(node, "TongTien"),
                    out decimal tongTien);

                decimal.TryParse(
                    XmlService.DocGiaTri(node, "DaThanhToan"),
                    out decimal daThanhToan);

                hd.TongTien = tongTien;
                hd.DaThanhToan = daThanhToan;

                hd.TrangThaiThanhToan =
                    XmlService.DocGiaTri(node, "TrangThaiThanhToan");

                hd.TrangThaiHoaDon =
                    XmlService.DocGiaTri(node, "TrangThaiHoaDon");

                hd.LyDoHuy = XmlService.DocGiaTri(node, "LyDoHuy");

                danhSachHoaDon.Add(hd);
            }
        }

        private string LayTenHang(string maHang)
        {
            XmlDocument doc = XmlService.DocXML("DanhMuc.xml");

            XmlNode node = doc.SelectSingleNode(
                "/DanhSachDanhMuc/HangHoa[@MaHang='" + maHang + "']");

            if (node == null)
                return "";

            return XmlService.DocGiaTri(node, "TenHang");
        }

        private string LayTenNhanVien(string maNV)
        {
            XmlDocument doc = XmlService.DocXML("NhanVien.xml");

            XmlNode node = doc.SelectSingleNode(
                "/DanhSachNhanVien/NhanVien[MaNV='" + maNV + "']");

            if (node == null)
                return maNV;

            return XmlService.DocGiaTri(node, "HoTen");
        }

        private void HienThiThongTinPhieu(string bienSo)
        {
            txtBienSo.Text = bienSo;
            txtKhachHang.Clear();

            XmlDocument docXe = XmlService.DocXML("Xe.xml");

            XmlNode nodeXe = docXe.SelectSingleNode(
                "/DanhSachXe/Xe[BienSo='" + bienSo + "']");

            if (nodeXe == null)
                return;

            string maKH = XmlService.DocGiaTri(nodeXe, "MaKH");

            XmlDocument docKH = XmlService.DocXML("KhachHang.xml");

            XmlNode nodeKH = docKH.SelectSingleNode(
                "/DanhSachKhachHang/KhachHang[MaKH='" + maKH + "']");

            if (nodeKH != null)
                txtKhachHang.Text =
                    XmlService.DocGiaTri(nodeKH, "TenKH");
        }

        private void cboMaPhieu_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            PhieuTiepNhan p =
                cboMaPhieu.SelectedItem as PhieuTiepNhan;

            if (p == null)
            {
                dgvChiTietHoaDon.DataSource = null;
                return;
            }

            HienThiThongTinPhieu(p.BienSo);
            HienThiChiTietHoaDon(p.MaPhieu);
        }


        private void CapNhatThanhToan()
        {
            decimal tongTien = 0;

            decimal.TryParse(
                txtTongTien.Text.Replace(",", ""),
                out tongTien);

            decimal daThanhToan = nudDaThanhToan.Value;

            decimal conPhaiTra = tongTien - daThanhToan;

            if (conPhaiTra < 0)
                conPhaiTra = 0;

            txtConPhaiTra.Text = conPhaiTra.ToString("N0");

            if (daThanhToan == 0)
                cboTrangThaiThanhToan.Text = "Chưa thanh toán";
            else if (daThanhToan < tongTien)
                cboTrangThaiThanhToan.Text = "Thanh toán một phần";
            else
                cboTrangThaiThanhToan.Text = "Đã thanh toán";
        }

        private void nudDaThanhToan_ValueChanged(
            object sender, EventArgs e)
        {
            decimal tongTien = 0;

            decimal.TryParse(
                txtTongTien.Text.Replace(",", ""),
                out tongTien);

            if (nudDaThanhToan.Value > tongTien)
                nudDaThanhToan.Value = tongTien;

            CapNhatThanhToan();
        }

        private void HienThiDanhSachHoaDon()
        {
            dgvHoaDon.DataSource = null;
            dgvHoaDon.DataSource = danhSachHoaDon.ToList();
        }

        private void dgvHoaDon_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string maHD =
                dgvHoaDon.Rows[e.RowIndex]
                .Cells["MaHD"].Value?.ToString();

            HoaDon hd = danhSachHoaDon
                .FirstOrDefault(x => x.MaHD == maHD);

            if (hd == null)
                return;

            HienThiHoaDonLenForm(hd);
        }

        private void HienThiHoaDonLenForm(HoaDon hd)
        {
            txtMaHD.Text = hd.MaHD;
            cboMaPhieu.SelectedValue = hd.MaPhieu;
            dtpNgayLap.Value = hd.NgayLap;

            txtNhanVien.Text = LayTenNhanVien(hd.MaNVLap);

            PhieuTiepNhan p = danhSachPhieu.FirstOrDefault(
                x => x.MaPhieu == hd.MaPhieu);

            if (p != null)
            {
                HienThiThongTinPhieu(p.BienSo);
                HienThiChiTietHoaDon(p.MaPhieu);
            }

            nudDaThanhToan.Value = Math.Min(
                hd.DaThanhToan, nudDaThanhToan.Maximum);

            CapNhatThanhToan();

            DatTrangThai(false);
        }

        private string TaoMaHoaDon()
        {
            int soLonNhat = 0;

            foreach (HoaDon hd in danhSachHoaDon)
            {
                string so = hd.MaHD.Replace("HD", "");

                if (int.TryParse(so, out int n) && n > soLonNhat)
                    soLonNhat = n;
            }

            return "HD" + (soLonNhat + 1).ToString("D3");
        }

        private void tsbThem_Click(object sender, EventArgs e)
        {
            LamMoiThongTin();

            dangThem = true;
            dangSua = false;

            txtMaHD.Text = TaoMaHoaDon();
            dtpNgayLap.Value = DateTime.Now;

            txtNhanVien.Text = nhanVienDangNhap?.HoTen ?? "";

            DatTrangThai(true);
        }

        private void tsbSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!");
                return;
            }

            HoaDon hd = danhSachHoaDon.FirstOrDefault(
                x => x.MaHD == txtMaHD.Text);

            if (hd == null)
                return;

            if (hd.DaThanhToan >= hd.TongTien)
            {
                MessageBox.Show(
                    "Hóa đơn đã thanh toán đủ, không thể sửa!");
                return;
            }

            dangSua = true;
            dangThem = false;

            DatTrangThai(true);

            cboMaPhieu.Enabled = false;
            nudDaThanhToan.Enabled = true;
        }

        private void tsbXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!");
                return;
            }

            HoaDon hd = danhSachHoaDon.FirstOrDefault(
                x => x.MaHD == txtMaHD.Text);

            if (hd == null)
                return;

            if (hd.DaThanhToan > 0)
            {
                MessageBox.Show(
                    "Hóa đơn đã có thanh toán, không thể xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa hóa đơn " + hd.MaHD + "?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes)
                return;

            danhSachHoaDon.Remove(hd);

            LuuDanhSachHoaDon();
            HienThiDanhSachHoaDon();
            LamMoiThongTin();

            MessageBox.Show("Xóa hóa đơn thành công!");
        }

        private void tsbLuu_Click(object sender, EventArgs e)
        {
            if (!dangThem && !dangSua)
                return;

            PhieuTiepNhan p =
                cboMaPhieu.SelectedItem as PhieuTiepNhan;

            if (p == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu tiếp nhận!");
                return;
            }

            if (dangThem && p.TrangThaiXuLy != "Hoàn thành")
            {
                MessageBox.Show(
                    "Chỉ được lập hóa đơn cho phiếu đã hoàn thành!");
                return;
            }

            decimal tongTien = 0;

            decimal.TryParse(
                txtTongTien.Text.Replace(",", ""),
                out tongTien);

            if (tongTien <= 0)
            {
                MessageBox.Show(
                    "Phiếu chưa có chi tiết dịch vụ hoặc phụ tùng!");
                return;
            }

            if (nudDaThanhToan.Value > tongTien)
            {
                MessageBox.Show(
                    "Số tiền thanh toán không được vượt quá tổng tiền!");
                return;
            }

            if (dangThem)
            {
                if (danhSachHoaDon.Any(
                    x => x.MaPhieu == p.MaPhieu))
                {
                    MessageBox.Show(
                        "Phiếu này đã được lập hóa đơn!");
                    return;
                }

                HoaDon hd = new HoaDon();

                hd.MaHD = txtMaHD.Text;
                hd.MaPhieu = p.MaPhieu;
                hd.MaNVLap = nhanVienDangNhap?.MaNV ?? "";
                hd.NgayLap = dtpNgayLap.Value;
                hd.TongTien = tongTien;
                hd.DaThanhToan = nudDaThanhToan.Value;
                hd.TrangThaiThanhToan = cboTrangThaiThanhToan.Text;
                hd.TrangThaiHoaDon = "Hợp lệ";
                hd.LyDoHuy = "";

                danhSachHoaDon.Add(hd);
            }
            else
            {
                HoaDon hd = danhSachHoaDon.FirstOrDefault(
                    x => x.MaHD == txtMaHD.Text);

                if (hd == null)
                    return;

                hd.DaThanhToan = nudDaThanhToan.Value;
                hd.TrangThaiThanhToan = cboTrangThaiThanhToan.Text;
            }

            LuuDanhSachHoaDon();

            dangThem = false;
            dangSua = false;

            DatTrangThai(false);
            HienThiDanhSachHoaDon();
            LamMoiThongTin();

            MessageBox.Show("Lưu hóa đơn thành công!");
        }
        private void HienThiChiTietHoaDon(string maPhieu)
        {
            var ketQua = danhSachChiTiet
                .Where(ct => ct.MaPhieu.Trim() == maPhieu.Trim())
                .Select(ct => new
                {
                    MaChiTiet = ct.MaChiTiet,
                    MaHang = ct.MaHang,
                    TenHang = LayTenHang(ct.MaHang),
                    LoaiHang = ct.LoaiHang,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.DonGia,
                    ThanhTien = ct.ThanhTien
                })
                .ToList();

            dgvChiTietHoaDon.DataSource = null;
            dgvChiTietHoaDon.AutoGenerateColumns = true;
            dgvChiTietHoaDon.DataSource = ketQua;

            dgvChiTietHoaDon.Visible = true;
            dgvChiTietHoaDon.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            decimal tongTien = ketQua.Sum(x => x.ThanhTien);
            txtTongTien.Text = tongTien.ToString("N0");

            CapNhatThanhToan();
        }
        private void tsbLamMoi_Click(object sender, EventArgs e)
        {
            TaiDanhSachHoaDon();
            HienThiDanhSachHoaDon();
            LamMoiThongTin();
        }

        private void LuuDanhSachHoaDon()
        {
            XmlDocument doc = new XmlDocument();

            XmlDeclaration declaration =
                doc.CreateXmlDeclaration("1.0", "utf-8", null);

            doc.AppendChild(declaration);

            XmlElement root =
                doc.CreateElement("DanhSachHoaDon");

            doc.AppendChild(root);

            foreach (HoaDon hd in danhSachHoaDon)
            {
                XmlElement node = doc.CreateElement("HoaDon");

                node.SetAttribute("MaHD", hd.MaHD);

                XmlService.GanGiaTri(doc, node, "MaPhieu", hd.MaPhieu);
                XmlService.GanGiaTri(doc, node, "MaNVLap", hd.MaNVLap);

                XmlService.GanGiaTri(
                    doc, node, "NgayLap",
                    hd.NgayLap.ToString("yyyy-MM-dd'T'HH:mm:ss"));

                XmlService.GanGiaTri(
                    doc, node, "TongTien",
                    hd.TongTien.ToString(CultureInfo.InvariantCulture));

                XmlService.GanGiaTri(
                    doc, node, "DaThanhToan",
                    hd.DaThanhToan.ToString(CultureInfo.InvariantCulture));

                XmlService.GanGiaTri(
                    doc, node, "TrangThaiThanhToan",
                    hd.TrangThaiThanhToan);

                XmlService.GanGiaTri(
                    doc, node, "TrangThaiHoaDon",
                    hd.TrangThaiHoaDon);

                XmlService.GanGiaTri(
                    doc, node, "LyDoHuy",
                    hd.LyDoHuy);

                root.AppendChild(node);
            }

            XmlService.LuuXML("HoaDon.xml", doc);
        }

        private void LamMoiThongTin()
        {
            txtMaHD.Clear();
            txtBienSo.Clear();
            txtKhachHang.Clear();

            txtTongTien.Text = "0";
            txtConPhaiTra.Text = "0";

            dtpNgayLap.Value = DateTime.Now;

            cboMaPhieu.SelectedIndex = -1;
            cboTrangThaiThanhToan.SelectedIndex = -1;

            nudDaThanhToan.Value = 0;

            dgvChiTietHoaDon.DataSource = null;

            txtNhanVien.Text = nhanVienDangNhap?.HoTen ?? "";

            dangThem = false;
            dangSua = false;

            DatTrangThai(false);
        }

        private void DatTrangThai(bool dangNhapLieu)
        {
            tsbThem.Enabled = !dangNhapLieu;
            tsbSua.Enabled = !dangNhapLieu;
            tsbXoa.Enabled = !dangNhapLieu;

            tsbLuu.Enabled = dangNhapLieu;
            tsbLamMoi.Enabled = !dangNhapLieu;

            cboMaPhieu.Enabled = dangNhapLieu;
            nudDaThanhToan.Enabled = dangNhapLieu;
        }

        private void btnXuatPhieuXSLT_Click(object sender, EventArgs e)
        {
            try
            {
                XslService.XuatHTML(
                    "PhieuTiepNhan.xml",
                    "DanhSachPhieu.xslt"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi xuất danh sách phiếu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void cboMaPhieu_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtMaHD_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnXuatHoaDonXSLT_Click_1(object sender, EventArgs e)
        {
            try
            {
                XslService.XuatHTML(
                    "HoaDon.xml",
                    "DanhSachHoaDon.xslt"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Lỗi xuất danh sách hóa đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnXuatPhieuXSLT_Click_1(object sender, EventArgs e)
        {
            try
            {
                XslService.XuatHTML(
                    "PhieuTiepNhan.xml",
                    "DanhSachPhieu.xslt"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Lỗi xuất danh sách phiếu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnXuatRSS_Click(object sender, EventArgs e)
        {
            try
            {
                RssService.XuatRSS();

                MessageBox.Show(
                    "Đã tạo bản tin RSS thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Lỗi tạo RSS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}
