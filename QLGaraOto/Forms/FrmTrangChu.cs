using System;
using System.Drawing;
using System.Windows.Forms;
using QLGaraOto.Models;
using QLGaraOto.Forms;
namespace QLGaraOto.Forms
{
    public partial class FrmTrangChu : Form
    {
        private NhanVien nhanVien;

        private Label lblTieuDe;
        private Label lblXinChao;
        private Label lblVaiTro;
        private Button btnDangXuat;

        public FrmTrangChu(NhanVien nhanVienDangNhap)
        {
            InitializeComponent();
            nhanVien = nhanVienDangNhap;
            tsbNhanVien.Click += tsbNhanVien_Click;
            tsbKhachHang.Click += tsbKhachHang_Click;
            tsbQuanLyXe.Click += tsbQuanLyXe_Click;
            tsbDanhMuc.Click += tsbDichVu_Click;
            tsbTiepNhan.Click += tsbTiepNhan_Click;
            tsbXuLyPhieu.Click += tsbXuLyPhieu_Click;
            tsbHoaDon.Click += tsbHoaDon_Click;
            tsbBaoCao.Click += tsbBaoCao_Click;
        }
        private void FrmTrangChu_Load(object sender, EventArgs e)
        {
            this.Text = "HỆ THỐNG QUẢN LÝ GARA Ô TÔ";

            if (nhanVien == null)
            {
                MessageBox.Show("Không có thông tin người đăng nhập!");
                this.Close();
                return;
            }

            if (nhanVien.ChucVu == "Admin")
            {
                tsbNhanVien.Visible = true;
            }
            else
            {
                tsbNhanVien.Visible = false;
            }
        }
        private void KhoiTaoGiaoDien()
        {
            this.Text = "Quản lý gara ô tô";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            lblTieuDe = new Label();
            lblTieuDe.Text = "HỆ THỐNG QUẢN LÝ GARA Ô TÔ";
            lblTieuDe.Font = new Font(
                "Arial", 20, FontStyle.Bold
            );
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 30);

            lblXinChao = new Label();
            lblXinChao.Text =
                "Xin chào: " + nhanVien.HoTen;
            lblXinChao.Font = new Font(
                "Arial", 12, FontStyle.Bold
            );
            lblXinChao.AutoSize = true;
            lblXinChao.Location = new Point(35, 110);

            lblVaiTro = new Label();
            lblVaiTro.Text =
                "Chức vụ: " + nhanVien.ChucVu;
            lblVaiTro.Font = new Font(
                "Arial", 11, FontStyle.Regular
            );
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(35, 150);

            btnDangXuat = new Button();
            btnDangXuat.Text = "ĐĂNG XUẤT";
            btnDangXuat.Size = new Size(130, 40);
            btnDangXuat.Location = new Point(35, 210);
            btnDangXuat.Click += tsbDangXuat_Click;

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(lblXinChao);
            this.Controls.Add(lblVaiTro);
            this.Controls.Add(btnDangXuat);
        }
        private void tsbBaoCao_Click(object sender, EventArgs e)
        {
            using (FrmBaoCao frm = new FrmBaoCao())
            {
                frm.ShowDialog(this);
            }
        }
        private void tsbDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void tsbHoaDon_Click(object sender, EventArgs e)
{
    using (FrmHoaDon frm = new FrmHoaDon(nhanVien))
    {
        frm.ShowDialog(this);
    }
}
        private void tsbKhachHang_Click(object sender, EventArgs e)
        {
            FrmKhachHang frm = new FrmKhachHang();
            frm.ShowDialog(this);
        }
        private void tsbNhanVien_Click(object sender, EventArgs e)
        {
            using (FrmNhanVien frm = new FrmNhanVien())
            {
                frm.ShowDialog(this);
            }
        }
        private void tsbQuanLyXe_Click(object sender, EventArgs e)
        {
            using (FrmXe frm = new FrmXe())
            {
                frm.ShowDialog(this);
            }
        }
        private void tsbXuLyPhieu_Click(object sender, EventArgs e)
        {
            using (FrmXuLyPhieu frm = new FrmXuLyPhieu())
            {
                frm.ShowDialog(this);
            }
        }
        private void tsbTiepNhan_Click(object sender, EventArgs e)
        {
            using (FrmTiepNhan frm = new FrmTiepNhan(nhanVien))
            {
                frm.ShowDialog(this);
            }
        }
        private void tsbDichVu_Click(object sender, EventArgs e)
        {
            using (FrmDanhMuc frm = new FrmDanhMuc())
            {
                frm.ShowDialog(this);
            }
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            FrmKhachHang frm = new FrmKhachHang();
            frm.ShowDialog(this);
        }

        private void dịchVụPhụTùngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tsbDangXuat_Click_1(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
