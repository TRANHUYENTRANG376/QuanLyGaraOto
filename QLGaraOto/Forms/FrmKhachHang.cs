using QLGaraOto.Models;
using QLGaraOto.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace QLGaraOto.Forms
{
    public partial class FrmKhachHang : Form
    {
        private List<KhachHang> danhSachKhachHang =
            new List<KhachHang>();
        public FrmKhachHang()
        {
            InitializeComponent();

            this.Load += FrmKhachHang_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
        }
        private void FrmKhachHang_Load(object sender, EventArgs e)
        {
            txtMaKH.ReadOnly = true;

            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            TaiDanhSachKhachHang();
            TaoMaKhachHang();
        }
        private void TaiDanhSachKhachHang()
        {
            try
            {
                XmlDocument doc = XmlService.DocXML("KhachHang.xml");

                danhSachKhachHang.Clear();

                XmlNodeList danhSach =
                    doc.DocumentElement.SelectNodes("KhachHang");

                foreach (XmlNode node in danhSach)
                {
                    KhachHang kh = new KhachHang();

                    kh.MaKH = XmlService.DocGiaTri(node, "MaKH");
                    kh.TenKH = XmlService.DocGiaTri(node, "TenKH");
                    kh.SDT = XmlService.DocGiaTri(node, "SDT");
                    kh.Email = XmlService.DocGiaTri(node, "Email");
                    kh.DiaChi = XmlService.DocGiaTri(node, "DiaChi");

                    danhSachKhachHang.Add(kh);
                }

                HienThiDanhSach(danhSachKhachHang);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đọc dữ liệu khách hàng: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void HienThiDanhSach(List<KhachHang> danhSach)
        {
            dgvKhachHang.DataSource = null;
            dgvKhachHang.DataSource = danhSach;

            if (dgvKhachHang.Columns.Count > 0)
            {
                dgvKhachHang.Columns["MaKH"].HeaderText =
                    "Mã khách hàng";

                dgvKhachHang.Columns["TenKH"].HeaderText =
                    "Họ tên khách hàng";

                dgvKhachHang.Columns["SDT"].HeaderText =
                    "Số điện thoại";

                dgvKhachHang.Columns["Email"].HeaderText =
                    "Email";

                dgvKhachHang.Columns["DiaChi"].HeaderText =
                    "Địa chỉ";
            }

            dgvKhachHang.ClearSelection();
        }
        private void TaoMaKhachHang()
        {
            int maLonNhat = 0;

            foreach (KhachHang kh in danhSachKhachHang)
            {
                if (!string.IsNullOrWhiteSpace(kh.MaKH) &&
                    kh.MaKH.StartsWith("KH"))
                {
                    int so;

                    if (int.TryParse(kh.MaKH.Substring(2), out so))
                    {
                        if (so > maLonNhat)
                        {
                            maLonNhat = so;
                        }
                    }
                }
            }

            txtMaKH.Text = "KH" + (maLonNhat + 1).ToString("D3");
        }
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!");
                txtTenKH.Focus();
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
                MessageBox.Show("Số điện thoại phải có từ 9 đến 11 chữ số!");
                txtSDT.Focus();
                return false;
            }

            string email = txtEmail.Text.Trim();

            if (email != "" &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email không đúng định dạng!");
                txtEmail.Focus();
                return false;
            }

            return true;
        }
        private bool KiemTraTrungSDT(string sdt, string maKHBoQua = "")
        {
            return danhSachKhachHang.Any(kh =>
                kh.SDT == sdt && kh.MaKH != maKHBoQua);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
            {
                return;
            }

            if (KiemTraTrungSDT(txtSDT.Text.Trim()))
            {
                MessageBox.Show("Số điện thoại này đã được đăng ký!");
                txtSDT.Focus();
                return;
            }

            try
            {
                XmlDocument doc = XmlService.DocXML("KhachHang.xml");

                XmlElement kh = doc.CreateElement("KhachHang");

                XmlService.GanGiaTri(doc, kh, "MaKH", txtMaKH.Text);
                XmlService.GanGiaTri(doc, kh, "TenKH", txtTenKH.Text.Trim());
                XmlService.GanGiaTri(doc, kh, "SDT", txtSDT.Text.Trim());
                XmlService.GanGiaTri(doc, kh, "Email", txtEmail.Text.Trim());
                XmlService.GanGiaTri(doc, kh, "DiaChi", txtDiaChi.Text.Trim());

                doc.DocumentElement.AppendChild(kh);

                XmlService.LuuXML("KhachHang.xml", doc);

                MessageBox.Show(
                    "Thêm khách hàng thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                TaiDanhSachKhachHang();
                LamMoiThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm khách hàng: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            if (!KiemTraDuLieu())
            {
                return;
            }

            if (KiemTraTrungSDT(
                txtSDT.Text.Trim(), txtMaKH.Text))
            {
                MessageBox.Show("Số điện thoại này đã thuộc khách hàng khác!");
                return;
            }

            try
            {
                XmlDocument doc = XmlService.DocXML("KhachHang.xml");

                XmlNode nodeCanSua = null;

                foreach (XmlNode node in
                    doc.DocumentElement.SelectNodes("KhachHang"))
                {
                    if (XmlService.DocGiaTri(node, "MaKH") ==
                        txtMaKH.Text)
                    {
                        nodeCanSua = node;
                        break;
                    }
                }

                if (nodeCanSua == null)
                {
                    MessageBox.Show("Không tìm thấy khách hàng cần sửa!");
                    return;
                }

                XmlService.GanGiaTri(doc, nodeCanSua, "TenKH",
                    txtTenKH.Text.Trim());

                XmlService.GanGiaTri(doc, nodeCanSua, "SDT",
                    txtSDT.Text.Trim());

                XmlService.GanGiaTri(doc, nodeCanSua, "Email",
                    txtEmail.Text.Trim());

                XmlService.GanGiaTri(doc, nodeCanSua, "DiaChi",
                    txtDiaChi.Text.Trim());

                XmlService.LuuXML("KhachHang.xml", doc);

                MessageBox.Show("Cập nhật khách hàng thành công!");

                TaiDanhSachKhachHang();
                LamMoiThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa khách hàng: " + ex.Message);
            }
        }
        private bool KhachHangDaCoXe(string maKH)
        {
            string duongDan = XmlService.LayDuongDan("Xe.xml");

            if (!System.IO.File.Exists(duongDan))
            {
                return false;
            }

            XmlDocument doc = XmlService.DocXML("Xe.xml");

            XmlNodeList danhSachXe =
                doc.DocumentElement.SelectNodes("Xe");

            foreach (XmlNode xe in danhSachXe)
            {
                if (XmlService.DocGiaTri(xe, "MaKH") == maKH)
                {
                    return true;
                }
            }

            return false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            string maKH = txtMaKH.Text;

            try
            {
                if (KhachHangDaCoXe(maKH))
                {
                    MessageBox.Show(
                        "Không thể xóa khách hàng này vì đã có xe trong hệ thống!",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult ketQua = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa khách hàng " + maKH + "?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (ketQua != DialogResult.Yes)
                {
                    return;
                }

                XmlDocument doc = XmlService.DocXML("KhachHang.xml");

                XmlNode nodeCanXoa = null;

                foreach (XmlNode node in
                    doc.DocumentElement.SelectNodes("KhachHang"))
                {
                    if (XmlService.DocGiaTri(node, "MaKH") == maKH)
                    {
                        nodeCanXoa = node;
                        break;
                    }
                }

                if (nodeCanXoa != null)
                {
                    doc.DocumentElement.RemoveChild(nodeCanXoa);

                    XmlService.LuuXML("KhachHang.xml", doc);

                    MessageBox.Show("Xóa khách hàng thành công!");

                    TaiDanhSachKhachHang();
                    LamMoiThongTin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa khách hàng: " + ex.Message);
            }
        }
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            List<KhachHang> ketQua = danhSachKhachHang
                .Where(kh =>
                    (kh.MaKH ?? "").ToLower().Contains(tuKhoa) ||
                    (kh.TenKH ?? "").ToLower().Contains(tuKhoa) ||
                    (kh.SDT ?? "").Contains(tuKhoa))
                .ToList();

            HienThiDanhSach(ketQua);
        }
        private void dgvKhachHang_SelectionChanged(
    object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null ||
                dgvKhachHang.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            KhachHang kh =
                dgvKhachHang.CurrentRow.DataBoundItem as KhachHang;

            if (kh == null)
            {
                return;
            }

            txtMaKH.Text = kh.MaKH;
            txtTenKH.Text = kh.TenKH;
            txtSDT.Text = kh.SDT;
            txtEmail.Text = kh.Email;
            txtDiaChi.Text = kh.DiaChi;
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiThongTin();
        }

        private void LamMoiThongTin()
        {
            txtTimKiem.Clear();

            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();

            dgvKhachHang.ClearSelection();

            TaoMaKhachHang();

            txtTenKH.Focus();
        }

        private void FrmKhachHang_Load_1(object sender, EventArgs e)
        {

        }
    }
}
