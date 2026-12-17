using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using QLGaraOto.Services;
using QLGaraOto.Models;
using QLGaraOto.Forms;
namespace QLGaraOto
{
    public partial class FrmDangNhap : Form
    {
        private NhanVien nhanVienDangNhap;
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }

        private void lblTenDangNhap_Click(object sender, EventArgs e)
        {

        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (tenDangNhap == "" || matKhau == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                nhanVienDangNhap =
                    DangNhapService.DangNhap(
                        tenDangNhap, matKhau
                    );

                if (nhanVienDangNhap == null)
                {
                    MessageBox.Show(
                        "Tên đăng nhập hoặc mật khẩu không chính xác!",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                MessageBox.Show(
                    "Xin chào " + nhanVienDangNhap.HoTen + "!",
                    "Đăng nhập thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Hide();

                FrmTrangChu frm =
                    new FrmTrangChu(nhanVienDangNhap);

                frm.FormClosed += (s, args) => this.Close();

                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể đăng nhập:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void chkHienMatKhau_CheckedChanged(
    object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar =
                !chkHienMatKhau.Checked;
        }
    }
}
