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
    public partial class FrmXe : Form
    {
        private DataTable bangXe;
        public FrmXe()
        {
            InitializeComponent();
            this.Load += FrmXe_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvXe.SelectionChanged += dgvXe_SelectionChanged;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmXe_Load(object sender, EventArgs e)
        {
            try
            {
                XmlService.KhoiTaoDuLieu();

                dtpNgayBaoDuong.ShowCheckBox = true;
                dtpNgayBaoDuong.Checked = false;

                txtBienSo.ReadOnly = false;

                CaiDatBangXe();
                TaiDanhSachKhachHang();
                TaiDanhSachXe();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu xe:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            private void CaiDatBangXe()
            { 
            bangXe = new DataTable();

            bangXe.Columns.Add("BienSo", typeof(string));
            bangXe.Columns.Add("TenKH", typeof(string));
            bangXe.Columns.Add("HangXe", typeof(string));
            bangXe.Columns.Add("DongXe", typeof(string));
            bangXe.Columns.Add("NamSX", typeof(int));
            bangXe.Columns.Add("SoKmHienTai", typeof(int));
            bangXe.Columns.Add("NgayBaoDuongTiepTheo", typeof(string));
            bangXe.Columns.Add("KmBaoDuongTiepTheo", typeof(string));

            dgvXe.DataSource = bangXe;

            dgvXe.Columns["BienSo"].HeaderText = "Biển số";
            dgvXe.Columns["TenKH"].HeaderText = "Khách hàng";
            dgvXe.Columns["HangXe"].HeaderText = "Hãng xe";
            dgvXe.Columns["DongXe"].HeaderText = "Dòng xe";
            dgvXe.Columns["NamSX"].HeaderText = "Năm sản xuất";
            dgvXe.Columns["SoKmHienTai"].HeaderText = "Số km hiện tại";
            dgvXe.Columns["NgayBaoDuongTiepTheo"].HeaderText = "Ngày bảo dưỡng";
            dgvXe.Columns["KmBaoDuongTiepTheo"].HeaderText = "Km bảo dưỡng";

            dgvXe.ReadOnly = true;
            dgvXe.AllowUserToAddRows = false;
            dgvXe.AllowUserToDeleteRows = false;
            dgvXe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvXe.MultiSelect = false;
            dgvXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void TaiDanhSachKhachHang()
        {
            XmlDocument doc = XmlService.DocXML("KhachHang.xml");

            DataTable bangKhachHang = new DataTable();
            bangKhachHang.Columns.Add("MaKH");
            bangKhachHang.Columns.Add("TenKH");

            XmlNodeList danhSach = doc.SelectNodes("/DanhSachKhachHang/KhachHang");

            foreach (XmlNode nut in danhSach)
            {
                DataRow dong = bangKhachHang.NewRow();
                dong["MaKH"] = XmlService.DocGiaTri(nut, "MaKH");
                dong["TenKH"] = XmlService.DocGiaTri(nut, "TenKH");
                bangKhachHang.Rows.Add(dong);
            }

            cboKhachHang.DataSource = bangKhachHang;
            cboKhachHang.DisplayMember = "TenKH";
            cboKhachHang.ValueMember = "MaKH";
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void TaiDanhSachXe()
        {
            bangXe.Rows.Clear();

            XmlDocument doc = XmlService.DocXML("Xe.xml");
            XmlNodeList danhSach = doc.SelectNodes("/DanhSachXe/Xe");

            foreach (XmlNode nut in danhSach)
            {
                string maKH = XmlService.DocGiaTri(nut, "MaKH");

                DataRow dong = bangXe.NewRow();

                dong["BienSo"] = XmlService.DocGiaTri(nut, "BienSo");
                dong["TenKH"] = LayTenKhachHang(maKH);
                dong["HangXe"] = XmlService.DocGiaTri(nut, "HangXe");
                dong["DongXe"] = XmlService.DocGiaTri(nut, "DongXe");
                dong["NamSX"] = LaySoNguyen(XmlService.DocGiaTri(nut, "NamSX"));
                dong["SoKmHienTai"] = LaySoNguyen(XmlService.DocGiaTri(nut, "SoKmHienTai"));
                dong["NgayBaoDuongTiepTheo"] = XmlService.DocGiaTri(nut, "NgayBaoDuongTiepTheo");
                dong["KmBaoDuongTiepTheo"] = XmlService.DocGiaTri(nut, "KmBaoDuongTiepTheo");

                bangXe.Rows.Add(dong);
            }

            LocDanhSachXe();
        }

        private string LayTenKhachHang(string maKH)
        {
            XmlDocument doc = XmlService.DocXML("KhachHang.xml");
            XmlNode nut = doc.SelectSingleNode(
                "/DanhSachKhachHang/KhachHang[MaKH='" + maKH + "']");

            if (nut == null) return "Không xác định";

            return XmlService.DocGiaTri(nut, "TenKH");
        }

        private int LaySoNguyen(string giaTri)
        {
            int ketQua;
            int.TryParse(giaTri, out ketQua);
            return ketQua;
        }

        private bool KiemTraDuLieu()
        {
            if (txtBienSo.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập biển số xe!");
                txtBienSo.Focus();
                return false;
            }

            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                cboKhachHang.Focus();
                return false;
            }

            if (txtHangXe.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập hãng xe!");
                txtHangXe.Focus();
                return false;
            }

            if (txtDongXe.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập dòng xe!");
                txtDongXe.Focus();
                return false;
            }

            if (nudNamSX.Value < 1900 || nudNamSX.Value > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Năm sản xuất không hợp lệ!");
                nudNamSX.Focus();
                return false;
            }

            if (dtpNgayBaoDuong.Checked &&
                dtpNgayBaoDuong.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Ngày bảo dưỡng tiếp theo không được ở quá khứ!");
                dtpNgayBaoDuong.Focus();
                return false;
            }

            if (dtpNgayBaoDuong.Checked &&
                nudKmBaoDuong.Value <= nudSoKm.Value)
            {
                MessageBox.Show("Km bảo dưỡng tiếp theo phải lớn hơn số km hiện tại!");
                nudKmBaoDuong.Focus();
                return false;
            }

            return true;
        }

        private bool BienSoDaTonTai(string bienSo)
        {
            XmlDocument doc = XmlService.DocXML("Xe.xml");

            foreach (XmlNode nut in doc.SelectNodes("/DanhSachXe/Xe"))
            {
                if (string.Equals(
                    XmlService.DocGiaTri(nut, "BienSo").Trim(),
                    bienSo.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            string bienSo = txtBienSo.Text.Trim();

            if (BienSoDaTonTai(bienSo))
            {
                MessageBox.Show("Biển số xe đã tồn tại!");
                txtBienSo.Focus();
                return;
            }

            try
            {
                XmlDocument doc = XmlService.DocXML("Xe.xml");
                XmlElement nutXe = doc.CreateElement("Xe");

                GhiThongTinXe(doc, nutXe);

                doc.DocumentElement.AppendChild(nutXe);
                XmlService.LuuXML("Xe.xml", doc);

                MessageBox.Show("Thêm xe thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachXe();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm xe:\n" + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            string bienSo = txtBienSo.Text.Trim();

            try
            {
                XmlDocument doc = XmlService.DocXML("Xe.xml");

                XmlNode nutXe = null;

                foreach (XmlNode nut in doc.SelectNodes("/DanhSachXe/Xe"))
                {
                    if (string.Equals(
                        XmlService.DocGiaTri(nut, "BienSo").Trim(),
                        bienSo,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        nutXe = nut;
                        break;
                    }
                }

                if (nutXe == null)
                {
                    MessageBox.Show("Không tìm thấy xe cần sửa!");
                    return;
                }

                GhiThongTinXe(doc, nutXe);
                XmlService.LuuXML("Xe.xml", doc);

                MessageBox.Show("Cập nhật thông tin xe thành công!");

                TaiDanhSachXe();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa xe:\n" + ex.Message);
            }
        }

        private void GhiThongTinXe(XmlDocument doc, XmlNode nutXe)
        {
            XmlService.GanGiaTri(doc, nutXe, "BienSo",
                txtBienSo.Text.Trim().ToUpper());

            XmlService.GanGiaTri(doc, nutXe, "MaKH",
                cboKhachHang.SelectedValue.ToString());

            XmlService.GanGiaTri(doc, nutXe, "HangXe",
                txtHangXe.Text.Trim());

            XmlService.GanGiaTri(doc, nutXe, "DongXe",
                txtDongXe.Text.Trim());

            XmlService.GanGiaTri(doc, nutXe, "NamSX",
                nudNamSX.Value.ToString("0"));

            XmlService.GanGiaTri(doc, nutXe, "SoKmHienTai",
                nudSoKm.Value.ToString("0"));

            XmlService.GanGiaTri(doc, nutXe, "NgayBaoDuongTiepTheo",
                dtpNgayBaoDuong.Checked
                    ? dtpNgayBaoDuong.Value.ToString("yyyy-MM-dd")
                    : "");

            XmlService.GanGiaTri(doc, nutXe, "KmBaoDuongTiepTheo",
                dtpNgayBaoDuong.Checked
                    ? nudKmBaoDuong.Value.ToString("0")
                    : "");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string bienSo = txtBienSo.Text.Trim();

            if (bienSo == "")
            {
                MessageBox.Show("Vui lòng chọn xe cần xóa!");
                return;
            }

            try
            {
                XmlDocument docPhieu = XmlService.DocXML("PhieuTiepNhan.xml");

                XmlNode phieuLienQuan = docPhieu.SelectSingleNode(
                    "/DanhSachPhieu/PhieuTiepNhan[BienSo='" + bienSo + "']");

                if (phieuLienQuan != null)
                {
                    MessageBox.Show(
                        "Không thể xóa xe đã có phiếu tiếp nhận!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa xe " + bienSo + "?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes) return;

                XmlDocument doc = XmlService.DocXML("Xe.xml");

                XmlNode nutXe = doc.SelectSingleNode(
                    "/DanhSachXe/Xe[BienSo='" + bienSo + "']");

                if (nutXe == null)
                {
                    MessageBox.Show("Không tìm thấy xe cần xóa!");
                    return;
                }

                doc.DocumentElement.RemoveChild(nutXe);
                XmlService.LuuXML("Xe.xml", doc);

                MessageBox.Show("Xóa xe thành công!");

                TaiDanhSachXe();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa xe:\n" + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            txtBienSo.Clear();
            txtHangXe.Clear();
            txtDongXe.Clear();

            if (cboKhachHang.Items.Count > 0)
                cboKhachHang.SelectedIndex = 0;

            nudNamSX.Value = nudNamSX.Minimum;
            nudSoKm.Value = nudSoKm.Minimum;
            nudKmBaoDuong.Value = nudKmBaoDuong.Minimum;

            dtpNgayBaoDuong.Checked = false;

            dgvXe.ClearSelection();
            txtBienSo.Focus();
        }
        private void dgvXe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvXe.CurrentRow == null ||
                dgvXe.CurrentRow.IsNewRow ||
                dgvXe.CurrentRow.Cells["BienSo"].Value == null)
                return;

            string bienSo = dgvXe.CurrentRow.Cells["BienSo"].Value.ToString();

            XmlDocument doc = XmlService.DocXML("Xe.xml");

            XmlNode nutXe = null;

            foreach (XmlNode nut in doc.SelectNodes("/DanhSachXe/Xe"))
            {
                if (XmlService.DocGiaTri(nut, "BienSo") == bienSo)
                {
                    nutXe = nut;
                    break;
                }
            }

            if (nutXe == null) return;

            txtBienSo.Text = XmlService.DocGiaTri(nutXe, "BienSo");

            string maKH = XmlService.DocGiaTri(nutXe, "MaKH");
            cboKhachHang.SelectedValue = maKH;

            txtHangXe.Text = XmlService.DocGiaTri(nutXe, "HangXe");
            txtDongXe.Text = XmlService.DocGiaTri(nutXe, "DongXe");

            GanGiaTriNumeric(nudNamSX,
                XmlService.DocGiaTri(nutXe, "NamSX"));

            GanGiaTriNumeric(nudSoKm,
                XmlService.DocGiaTri(nutXe, "SoKmHienTai"));

            string ngay = XmlService.DocGiaTri(nutXe, "NgayBaoDuongTiepTheo");
            string km = XmlService.DocGiaTri(nutXe, "KmBaoDuongTiepTheo");

            if (DateTime.TryParseExact(ngay, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ngayBaoDuong))
            {
                dtpNgayBaoDuong.Value = ngayBaoDuong;
                dtpNgayBaoDuong.Checked = true;
            }
            else
            {
                dtpNgayBaoDuong.Checked = false;
            }

            GanGiaTriNumeric(nudKmBaoDuong, km);
        }

        private void GanGiaTriNumeric(NumericUpDown control, string giaTri)
        {
            decimal so;

            if (decimal.TryParse(giaTri, out so))
            {
                if (so < control.Minimum) so = control.Minimum;
                if (so > control.Maximum) so = control.Maximum;

                control.Value = so;
            }
            else
            {
                control.Value = control.Minimum;
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LocDanhSachXe();
        }

        private void LocDanhSachXe()
        {
            if (bangXe == null) return;

            string tuKhoa = txtTimKiem.Text.Trim().Replace("'", "''");

            if (tuKhoa == "")
            {
                bangXe.DefaultView.RowFilter = "";
                return;
            }

            bangXe.DefaultView.RowFilter =
                "BienSo LIKE '%" + tuKhoa +
                "%' OR TenKH LIKE '%" + tuKhoa +
                "%' OR HangXe LIKE '%" + tuKhoa +
                "%' OR DongXe LIKE '%" + tuKhoa + "%'";
        }
    }
}