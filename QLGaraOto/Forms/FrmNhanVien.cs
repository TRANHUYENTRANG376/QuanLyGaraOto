using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLGaraOto.Models;
using QLGaraOto.Services;
using System.Text.RegularExpressions;
using System.Xml;
namespace QLGaraOto.Forms
{
    public partial class FrmNhanVien : Form
    {
        private List<NhanVien> danhSachNhanVien =
            new List<NhanVien>();
        public FrmNhanVien()
        {
            InitializeComponent();
            this.Load += FrmNhanVien_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvNhanVien.SelectionChanged += dgvNhanVien_SelectionChanged;
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            txtMaNV.ReadOnly = true;

            cboChucVu.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboChucVu.Items.Clear();
            cboChucVu.Items.Add("Admin");
            cboChucVu.Items.Add("Nhân viên");
            cboChucVu.Items.Add("Thợ kỹ thuật");

            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            chkTrangThai.Checked = true;

            TaiDanhSachNhanVien();
            TaoMaNhanVien();
        }
        private void TaiDanhSachNhanVien()
        {
            try
            {
                XmlDocument doc =
                    XmlService.DocXML("NhanVien.xml");

                danhSachNhanVien.Clear();

                XmlNodeList danhSach =
                    doc.DocumentElement.SelectNodes("NhanVien");

                foreach (XmlNode node in danhSach)
                {
                    NhanVien nv = new NhanVien();

                    nv.MaNV =
                        XmlService.DocGiaTri(node, "MaNV");

                    nv.HoTen =
                        XmlService.DocGiaTri(node, "HoTen");

                    nv.SDT =
                        XmlService.DocGiaTri(node, "SDT");

                    nv.DiaChi =
                        XmlService.DocGiaTri(node, "DiaChi");

                    nv.ChucVu =
                        XmlService.DocGiaTri(node, "ChucVu");

                    bool trangThai;
                    bool.TryParse(
                        XmlService.DocGiaTri(node, "TrangThai"),
                        out trangThai);

                    nv.TrangThai = trangThai;

                    danhSachNhanVien.Add(nv);
                }

                HienThiDanhSach(danhSachNhanVien);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đọc dữ liệu nhân viên: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void HienThiDanhSach(List<NhanVien> danhSach)
        {
            dgvNhanVien.DataSource = null;
            dgvNhanVien.DataSource = danhSach;

            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.Columns["MaNV"].HeaderText =
                    "Mã nhân viên";

                dgvNhanVien.Columns["HoTen"].HeaderText =
                    "Họ tên";

                dgvNhanVien.Columns["SDT"].HeaderText =
                    "Số điện thoại";

                dgvNhanVien.Columns["DiaChi"].HeaderText =
                    "Địa chỉ";

                dgvNhanVien.Columns["ChucVu"].HeaderText =
                    "Chức vụ";

                dgvNhanVien.Columns["TrangThai"].HeaderText =
                    "Đang làm việc";

                dgvNhanVien.Columns["TrangThai"].Width = 100;
            }

            dgvNhanVien.ClearSelection();
        }
        private void TaoMaNhanVien()
        {
            int maLonNhat = 0;

            foreach (NhanVien nv in danhSachNhanVien)
            {
                if (!string.IsNullOrWhiteSpace(nv.MaNV) &&
                    nv.MaNV.StartsWith("NV"))
                {
                    int so;

                    if (int.TryParse(
                        nv.MaNV.Substring(2), out so))
                    {
                        if (so > maLonNhat)
                            maLonNhat = so;
                    }
                }
            }

            txtMaNV.Text =
                "NV" + (maLonNhat + 1).ToString("D3");
        }
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên!");
                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                txtSDT.Focus();
                return false;
            }

            string sdt = txtSDT.Text.Trim();

            if (!Regex.IsMatch(sdt, @"^[0-9]{9,11}$"))
            {
                MessageBox.Show(
                    "Số điện thoại phải có từ 9 đến 11 chữ số!");
                txtSDT.Focus();
                return false;
            }

            if (cboChucVu.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!");
                cboChucVu.Focus();
                return false;
            }

            return true;
        }
        private bool KiemTraTrungSDT(
            string sdt, string maNVBoQua = "")
        {
            return danhSachNhanVien.Any(nv =>
                nv.SDT == sdt &&
                nv.MaNV != maNVBoQua);
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            if (KiemTraTrungSDT(txtSDT.Text.Trim()))
            {
                MessageBox.Show(
                    "Số điện thoại này đã được sử dụng!");
                txtSDT.Focus();
                return;
            }

            try
            {
                XmlDocument doc =
                    XmlService.DocXML("NhanVien.xml");

                XmlElement nv =
                    doc.CreateElement("NhanVien");

                XmlService.GanGiaTri(
                    doc, nv, "MaNV", txtMaNV.Text);

                XmlService.GanGiaTri(
                    doc, nv, "HoTen", txtHoTen.Text.Trim());

                XmlService.GanGiaTri(
                    doc, nv, "SDT", txtSDT.Text.Trim());

                XmlService.GanGiaTri(
                    doc, nv, "DiaChi", txtDiaChi.Text.Trim());

                XmlService.GanGiaTri(
                    doc, nv, "ChucVu",
                    cboChucVu.SelectedItem.ToString());

                XmlService.GanGiaTri(
                    doc, nv, "TrangThai",
                    chkTrangThai.Checked.ToString());

                doc.DocumentElement.AppendChild(nv);

                XmlService.LuuXML("NhanVien.xml", doc);

                MessageBox.Show(
                    "Thêm nhân viên thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TaiDanhSachNhanVien();
                LamMoiThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm nhân viên: " + ex.Message);
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            if (!KiemTraDuLieu())
                return;

            if (KiemTraTrungSDT(
                txtSDT.Text.Trim(), txtMaNV.Text))
            {
                MessageBox.Show(
                    "Số điện thoại này đã thuộc nhân viên khác!");
                return;
            }

            try
            {
                XmlDocument doc =
                    XmlService.DocXML("NhanVien.xml");

                XmlNode nodeCanSua = null;

                foreach (XmlNode node in
                    doc.DocumentElement.SelectNodes("NhanVien"))
                {
                    if (XmlService.DocGiaTri(node, "MaNV")
                        == txtMaNV.Text)
                    {
                        nodeCanSua = node;
                        break;
                    }
                }

                if (nodeCanSua == null)
                {
                    MessageBox.Show(
                        "Không tìm thấy nhân viên cần sửa!");
                    return;
                }

                XmlService.GanGiaTri(
                    doc, nodeCanSua, "HoTen",
                    txtHoTen.Text.Trim());

                XmlService.GanGiaTri(
                    doc, nodeCanSua, "SDT",
                    txtSDT.Text.Trim());

                XmlService.GanGiaTri(
                    doc, nodeCanSua, "DiaChi",
                    txtDiaChi.Text.Trim());

                XmlService.GanGiaTri(
                    doc, nodeCanSua, "ChucVu",
                    cboChucVu.SelectedItem.ToString());

                XmlService.GanGiaTri(
                    doc, nodeCanSua, "TrangThai",
                    chkTrangThai.Checked.ToString());

                XmlService.LuuXML("NhanVien.xml", doc);

                MessageBox.Show(
                    "Cập nhật nhân viên thành công!");

                TaiDanhSachNhanVien();
                LamMoiThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi sửa nhân viên: " + ex.Message);
            }
        }
        private bool NhanVienDangDuocSuDung(string maNV)
        {
            XmlDocument docPhieu =
                XmlService.DocXML("PhieuTiepNhan.xml");

            XmlNodeList danhSachPhieu =
                docPhieu.DocumentElement.SelectNodes("PhieuTiepNhan");

            foreach (XmlNode phieu in danhSachPhieu)
            {
                string maNVNhan =
                    XmlService.DocGiaTri(phieu, "MaNVTiepNhan");

                string maTho =
                    XmlService.DocGiaTri(phieu, "MaTho");

                if (maNVNhan == maNV || maTho == maNV)
                    return true;
            }
            XmlDocument docHoaDon =
                XmlService.DocXML("HoaDon.xml");

            XmlNodeList danhSachHoaDon =
                docHoaDon.DocumentElement.SelectNodes("HoaDon");

            foreach (XmlNode hoaDon in danhSachHoaDon)
            {
                string maNVLap =
                    XmlService.DocGiaTri(hoaDon, "MaNVLap");

                if (maNVLap == maNV)
                    return true;
            }

            return false;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            string maNV = txtMaNV.Text;

            try
            {
                if (NhanVienDangDuocSuDung(maNV))
                {
                    MessageBox.Show(
                        "Nhân viên đã phát sinh phiếu tiếp nhận " +
                        "hoặc hóa đơn nên không thể xóa!\n" +
                        "Bạn hãy chuyển trạng thái sang ngừng hoạt động.",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult ketQua = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nhân viên " +
                    maNV + "?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (ketQua != DialogResult.Yes)
                    return;

                XmlDocument doc =
                    XmlService.DocXML("NhanVien.xml");

                XmlNode nodeCanXoa = null;

                foreach (XmlNode node in
                    doc.DocumentElement.SelectNodes("NhanVien"))
                {
                    if (XmlService.DocGiaTri(node, "MaNV") == maNV)
                    {
                        nodeCanXoa = node;
                        break;
                    }
                }

                if (nodeCanXoa != null)
                {
                    doc.DocumentElement.RemoveChild(nodeCanXoa);

                    XmlService.LuuXML("NhanVien.xml", doc);

                    MessageBox.Show("Xóa nhân viên thành công!");

                    TaiDanhSachNhanVien();
                    LamMoiThongTin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa nhân viên: " + ex.Message);
            }
        }
        private void txtTimKiem_TextChanged(
            object sender, EventArgs e)
        {
            string tuKhoa =
                txtTimKiem.Text.Trim().ToLower();

            List<NhanVien> ketQua = danhSachNhanVien
                .Where(nv =>
                    (nv.MaNV ?? "").ToLower().Contains(tuKhoa) ||
                    (nv.HoTen ?? "").ToLower().Contains(tuKhoa) ||
                    (nv.SDT ?? "").Contains(tuKhoa) ||
                    (nv.ChucVu ?? "").ToLower().Contains(tuKhoa))
                .ToList();

            HienThiDanhSach(ketQua);
        }
        private void dgvNhanVien_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null ||
                dgvNhanVien.CurrentRow.DataBoundItem == null)
                return;

            NhanVien nv =
                dgvNhanVien.CurrentRow.DataBoundItem as NhanVien;

            if (nv == null)
                return;

            txtMaNV.Text = nv.MaNV;
            txtHoTen.Text = nv.HoTen;
            txtSDT.Text = nv.SDT;
            txtDiaChi.Text = nv.DiaChi;

            cboChucVu.SelectedItem = nv.ChucVu;

            chkTrangThai.Checked = nv.TrangThai;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiThongTin();
        }

        private void LamMoiThongTin()
        {
            txtTimKiem.Clear();

            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();

            cboChucVu.SelectedIndex = -1;
            chkTrangThai.Checked = true;

            dgvNhanVien.ClearSelection();

            TaoMaNhanVien();

            txtHoTen.Focus();
        }
        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
