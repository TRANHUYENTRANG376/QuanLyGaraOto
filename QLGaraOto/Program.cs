using System;
using System.Windows.Forms;
using QLGaraOto.Services;

namespace QLGaraOto
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                XmlService.KhoiTaoDuLieu();

                Application.Run(new FrmDangNhap());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi khi khởi động chương trình:\n" + ex.Message,
                    "Thông báo lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
