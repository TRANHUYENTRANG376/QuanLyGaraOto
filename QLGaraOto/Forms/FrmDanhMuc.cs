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
    public partial class FrmDanhMuc : Form
    {
        private List<DanhMuc> danhSachDanhMuc = new List<DanhMuc>();
        private BindingSource nguonDuLieu = new BindingSource();
        public FrmDanhMuc()
        {
            InitializeComponent();
            this.Load += FrmDanhMuc_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            cboLocLoaiHang.SelectedIndexChanged += cboLocLoaiHang_SelectedIndexChanged;
            cboLoaiHang.SelectedIndexChanged += cboLoaiHang_SelectedIndexChanged;
            dgvDanhMuc.SelectionChanged += dgvDanhMuc_SelectionChanged;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void FrmDanhMuc_Load(object sender, EventArgs e)
        {
            try
            {
                XmlService.KhoiTaoDuLieu();

                cboLoaiHang.Items.Clear();
                cboLoaiHang.Items.Add("Dịch vụ");
                cboLoaiHang.Items.Add("Phụ tùng");

                cboLocLoaiHang.Items.Clear();
                cboLocLoaiHang.Items.Add("Tất cả");
                cboLocLoaiHang.Items.Add("Dịch vụ");
                cboLocLoaiHang.Items.Add("Phụ tùng");
                cboLocLoaiHang.SelectedIndex = 0;

                cboNhomDichVu.Items.Clear();
                cboNhomDichVu.Items.Add("Rửa xe");
                cboNhomDichVu.Items.Add("Bảo dưỡng");
                cboNhomDichVu.Items.Add("Sửa chữa");
                cboNhomDichVu.Items.Add("Khác");

                CaiDatBang();
                TaiDanhSachDanhMuc();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh mục:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CaiDatBang()
        {
            dgvDanhMuc.AutoGenerateColumns = true;
            dgvDanhMuc.DataSource = null;
            dgvDanhMuc.Columns.Clear();

            dgvDanhMuc.ReadOnly = true;
            dgvDanhMuc.AllowUserToAddRows = false;
            dgvDanhMuc.AllowUserToDeleteRows = false;
            dgvDanhMuc.MultiSelect = false;
            dgvDanhMuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void TaiDanhSachDanhMuc()
        {
            danhSachDanhMuc.Clear();

            XmlDocument doc = XmlService.DocXML("DanhMuc.xml");

            XmlNodeList danhSach = doc.SelectNodes("/DanhSachDanhMuc/HangHoa");

            foreach (XmlNode nut in danhSach)
            {
                DanhMuc item = new DanhMuc();

                item.MaHang = nut.Attributes["MaHang"]?.Value ?? "";
                item.TenHang = XmlService.DocGiaTri(nut, "TenHang");
                item.LoaiHang = XmlService.DocGiaTri(nut, "LoaiHang");
                item.NhomDichVu = XmlService.DocGiaTri(nut, "NhomDichVu");
                item.DonViTinh = XmlService.DocGiaTri(nut, "DonViTinh");

                decimal donGia;
                decimal.TryParse(
                    XmlService.DocGiaTri(nut, "DonGia"),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out donGia);

                item.DonGia = donGia;

                int soLuong;
                if (int.TryParse(
                    XmlService.DocGiaTri(nut, "SoLuongTon"), out soLuong))
                    item.SoLuongTon = soLuong;
                else
                    item.SoLuongTon = null;

                item.MoTa = XmlService.DocGiaTri(nut, "MoTa");

                danhSachDanhMuc.Add(item);
            }

            HienThiDanhSach();
        }

        private void HienThiDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            string loaiLoc = cboLocLoaiHang.SelectedItem == null
                ? "Tất cả"
                : cboLocLoaiHang.SelectedItem.ToString();

            var ketQua = danhSachDanhMuc.Where(x =>
                (loaiLoc == "Tất cả" || x.LoaiHang == loaiLoc)
                &&
                (
                    string.IsNullOrEmpty(tuKhoa)
                    || (x.MaHang ?? "").ToLower().Contains(tuKhoa)
                    || (x.TenHang ?? "").ToLower().Contains(tuKhoa)
                    || (x.LoaiHang ?? "").ToLower().Contains(tuKhoa)
                    || (x.NhomDichVu ?? "").ToLower().Contains(tuKhoa)
                )
            ).ToList();

            nguonDuLieu.DataSource = ketQua;
            dgvDanhMuc.DataSource = nguonDuLieu;

            if (dgvDanhMuc.Columns["MaHang"] != null)
                dgvDanhMuc.Columns["MaHang"].HeaderText = "Mã hàng";

            if (dgvDanhMuc.Columns["TenHang"] != null)
                dgvDanhMuc.Columns["TenHang"].HeaderText = "Tên hàng";

            if (dgvDanhMuc.Columns["LoaiHang"] != null)
                dgvDanhMuc.Columns["LoaiHang"].HeaderText = "Loại hàng";

            if (dgvDanhMuc.Columns["NhomDichVu"] != null)
                dgvDanhMuc.Columns["NhomDichVu"].HeaderText = "Nhóm dịch vụ";

            if (dgvDanhMuc.Columns["DonViTinh"] != null)
                dgvDanhMuc.Columns["DonViTinh"].HeaderText = "Đơn vị tính";

            if (dgvDanhMuc.Columns["DonGia"] != null)
            {
                dgvDanhMuc.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvDanhMuc.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            }

            if (dgvDanhMuc.Columns["SoLuongTon"] != null)
                dgvDanhMuc.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";

            if (dgvDanhMuc.Columns["MoTa"] != null)
                dgvDanhMuc.Columns["MoTa"].HeaderText = "Mô tả";
        }

        private void cboLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiHang.SelectedItem == null) return;

            bool laDichVu = cboLoaiHang.SelectedItem.ToString() == "Dịch vụ";

            cboNhomDichVu.Enabled = laDichVu;
            nudSoLuongTon.Enabled = !laDichVu;

            if (!laDichVu)
            {
                cboNhomDichVu.SelectedIndex = -1;
                nudSoLuongTon.Value = 0;
            }
        }

        private bool KiemTraDuLieu()
        {
            if (cboLoaiHang.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại hàng!");
                cboLoaiHang.Focus();
                return false;
            }

            if (txtTenHang.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên hàng!");
                txtTenHang.Focus();
                return false;
            }

            if (txtDonViTinh.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đơn vị tính!");
                txtDonViTinh.Focus();
                return false;
            }

            string loai = cboLoaiHang.SelectedItem.ToString();

            if (loai == "Dịch vụ" && cboNhomDichVu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn nhóm dịch vụ!");
                cboNhomDichVu.Focus();
                return false;
            }

            if (nudDonGia.Value <= 0)
            {
                MessageBox.Show("Đơn giá phải lớn hơn 0!");
                nudDonGia.Focus();
                return false;
            }

            return true;
        }

        private string TaoMaHang(string loaiHang)
        {
            string tienTo = loaiHang == "Dịch vụ" ? "DV" : "PT";

            int soLonNhat = 0;

            foreach (DanhMuc item in danhSachDanhMuc)
            {
                if (item.MaHang != null && item.MaHang.StartsWith(tienTo))
                {
                    string phanSo = item.MaHang.Substring(tienTo.Length);
                    int so;

                    if (int.TryParse(phanSo, out so) && so > soLonNhat)
                        soLonNhat = so;
                }
            }

            return tienTo + (soLonNhat + 1).ToString("D3");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                string loai = cboLoaiHang.SelectedItem.ToString();

                DanhMuc item = new DanhMuc();

                item.MaHang = TaoMaHang(loai);
                item.TenHang = txtTenHang.Text.Trim();
                item.LoaiHang = loai;
                item.NhomDichVu = loai == "Dịch vụ"
                    ? cboNhomDichVu.SelectedItem.ToString()
                    : "";
                item.DonViTinh = txtDonViTinh.Text.Trim();
                item.DonGia = nudDonGia.Value;
                item.SoLuongTon = loai == "Phụ tùng"
                    ? (int?)nudSoLuongTon.Value
                    : null;
                item.MoTa = txtMoTa.Text.Trim();

                danhSachDanhMuc.Add(item);
                LuuDanhSachXML();

                MessageBox.Show("Thêm danh mục thành công!\nMã hàng: " + item.MaHang,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachDanhMuc();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm danh mục:\n" + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            if (txtMaHang.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!");
                return;
            }

            try
            {
                DanhMuc item = danhSachDanhMuc.FirstOrDefault(
                    x => x.MaHang == txtMaHang.Text.Trim());

                if (item == null)
                {
                    MessageBox.Show("Không tìm thấy danh mục cần sửa!");
                    return;
                }

                item.TenHang = txtTenHang.Text.Trim();
                item.LoaiHang = cboLoaiHang.SelectedItem.ToString();
                item.NhomDichVu = item.LoaiHang == "Dịch vụ"
                    ? cboNhomDichVu.SelectedItem.ToString()
                    : "";
                item.DonViTinh = txtDonViTinh.Text.Trim();
                item.DonGia = nudDonGia.Value;
                item.SoLuongTon = item.LoaiHang == "Phụ tùng"
                    ? (int?)nudSoLuongTon.Value
                    : null;
                item.MoTa = txtMoTa.Text.Trim();

                LuuDanhSachXML();

                MessageBox.Show("Cập nhật danh mục thành công!");

                TaiDanhSachDanhMuc();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa danh mục:\n" + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maHang = txtMaHang.Text.Trim();

            if (maHang == "")
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!");
                return;
            }

            try
            {
                XmlDocument docChiTiet = XmlService.DocXML("ChiTietPhieu.xml");

                XmlNode chiTietLienQuan = docChiTiet.SelectSingleNode(
                    "/DanhSachChiTiet/ChiTietPhieu[MaHang='" + maHang + "']");

                if (chiTietLienQuan != null)
                {
                    MessageBox.Show(
                        "Không thể xóa dịch vụ hoặc phụ tùng đã được sử dụng trong phiếu tiếp nhận!",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa danh mục " + maHang + "?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes) return;

                DanhMuc item = danhSachDanhMuc.FirstOrDefault(
                    x => x.MaHang == maHang);

                if (item == null)
                {
                    MessageBox.Show("Không tìm thấy danh mục!");
                    return;
                }

                danhSachDanhMuc.Remove(item);
                LuuDanhSachXML();

                MessageBox.Show("Xóa danh mục thành công!");

                TaiDanhSachDanhMuc();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa danh mục:\n" + ex.Message);
            }
        }
private void LuuDanhSachXML()
        {
            XmlDocument doc = XmlService.DocXML("DanhMuc.xml");

            XmlElement nutGoc = doc.DocumentElement;
            nutGoc.RemoveAll();

            foreach (DanhMuc item in danhSachDanhMuc)
            {
                XmlElement nut = doc.CreateElement("HangHoa");

                nut.SetAttribute("MaHang", item.MaHang);

                XmlService.GanGiaTri(doc, nut, "TenHang", item.TenHang);
                XmlService.GanGiaTri(doc, nut, "LoaiHang", item.LoaiHang);
                XmlService.GanGiaTri(doc, nut, "NhomDichVu", item.NhomDichVu);
                XmlService.GanGiaTri(doc, nut, "DonViTinh", item.DonViTinh);

                XmlService.GanGiaTri(doc, nut, "DonGia",
                    item.DonGia.ToString(CultureInfo.InvariantCulture));

                XmlService.GanGiaTri(doc, nut, "SoLuongTon",
                    item.SoLuongTon.HasValue
                        ? item.SoLuongTon.Value.ToString()
                        : "");

                XmlService.GanGiaTri(doc, nut, "MoTa", item.MoTa);

                nutGoc.AppendChild(nut);
            }

            XmlService.LuuXML("DanhMuc.xml", doc);
        }

        private void dgvDanhMuc_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhMuc.CurrentRow == null ||
                dgvDanhMuc.CurrentRow.IsNewRow ||
                dgvDanhMuc.CurrentRow.DataBoundItem == null)
                return;

            DanhMuc item = dgvDanhMuc.CurrentRow.DataBoundItem as DanhMuc;

            if (item == null) return;

            txtMaHang.Text = item.MaHang;
            txtTenHang.Text = item.TenHang;

            cboLoaiHang.SelectedItem = item.LoaiHang;

            if (item.LoaiHang == "Dịch vụ")
                cboNhomDichVu.SelectedItem = item.NhomDichVu;
            else
                cboNhomDichVu.SelectedIndex = -1;

            txtDonViTinh.Text = item.DonViTinh;
            nudDonGia.Value = Math.Min(nudDonGia.Maximum,
                Math.Max(nudDonGia.Minimum, item.DonGia));

            nudSoLuongTon.Value = item.SoLuongTon.HasValue
                ? Math.Min(nudSoLuongTon.Maximum,
                    Math.Max(nudSoLuongTon.Minimum, item.SoLuongTon.Value))
                : nudSoLuongTon.Minimum;

            txtMoTa.Text = item.MoTa;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        private void cboLocLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            txtMaHang.Clear();
            txtTenHang.Clear();
            txtDonViTinh.Clear();
            txtMoTa.Clear();

            cboLoaiHang.SelectedIndex = -1;
            cboNhomDichVu.SelectedIndex = -1;

            nudDonGia.Value = nudDonGia.Minimum;
            nudSoLuongTon.Value = nudSoLuongTon.Minimum;

            dgvDanhMuc.ClearSelection();
            txtTenHang.Focus();
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {

        }
    }
}
