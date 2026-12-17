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
    public partial class FrmBaoCao : Form
    {
        private List<HoaDon> danhSachHoaDon = new List<HoaDon>();
        private List<PhieuTiepNhan> danhSachPhieu = new List<PhieuTiepNhan>();
        public FrmBaoCao()
        {
            InitializeComponent();
            Load += FrmBaoCao_Load;
            btnThongKe.Click += btnThongKe_Click;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmBaoCao_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Format = DateTimePickerFormat.Short;

            dtpTuNgay.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtpDenNgay.Value = DateTime.Today;

            dgvBaoCaoDoanhThu.ReadOnly = true;
            dgvBaoCaoDoanhThu.AllowUserToAddRows = false;
            dgvBaoCaoDoanhThu.AllowUserToDeleteRows = false;
            dgvBaoCaoDoanhThu.AutoGenerateColumns = true;
            dgvBaoCaoDoanhThu.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvBaoCaoDoanhThu.MultiSelect = false;
            dgvBaoCaoDoanhThu.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            TaiDanhSachHoaDon();
            TaiDanhSachPhieu();

            ThongKe();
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
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime ngayLap);

                hd.NgayLap = ngayLap;

                decimal.TryParse(
                    XmlService.DocGiaTri(node, "TongTien"),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal tongTien);

                decimal.TryParse(
                    XmlService.DocGiaTri(node, "DaThanhToan"),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal daThanhToan);

                hd.TongTien = tongTien;
                hd.DaThanhToan = daThanhToan;

                hd.TrangThaiThanhToan =
                    XmlService.DocGiaTri(node, "TrangThaiThanhToan");

                hd.TrangThaiHoaDon =
                    XmlService.DocGiaTri(node, "TrangThaiHoaDon");

                hd.LyDoHuy =
                    XmlService.DocGiaTri(node, "LyDoHuy");

                danhSachHoaDon.Add(hd);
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
                PhieuTiepNhan p = new PhieuTiepNhan();

                p.MaPhieu = node.Attributes["MaPhieu"]?.Value ?? "";
                p.BienSo = XmlService.DocGiaTri(node, "BienSo");

                DateTime.TryParse(
                    XmlService.DocGiaTri(node, "NgayTiepNhan"),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime ngayTiepNhan);

                p.NgayTiepNhan = ngayTiepNhan;

                p.TrangThaiXuLy =
                    XmlService.DocGiaTri(node, "TrangThaiXuLy");

                danhSachPhieu.Add(p);
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ThongKe();
        }

        private void ThongKe()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            // Lọc hóa đơn hợp lệ theo ngày lập
            var hoaDonTheoNgay = danhSachHoaDon
                .Where(hd =>
                    hd.NgayLap.Date >= tuNgay &&
                    hd.NgayLap.Date <= denNgay &&
                    hd.TrangThaiHoaDon == "Hợp lệ")
                .ToList();

            // Lọc phiếu tiếp nhận theo ngày tiếp nhận
            var phieuTheoNgay = danhSachPhieu
                .Where(p =>
                    p.NgayTiepNhan.Date >= tuNgay &&
                    p.NgayTiepNhan.Date <= denNgay)
                .ToList();

            // Tính các chỉ số tổng quan
            decimal tongDoanhThu =
                hoaDonTheoNgay.Sum(hd => hd.TongTien);

            lblTongDoanhThu.Text =
                tongDoanhThu.ToString("N0") + " VNĐ";

            lblSoHoaDon.Text =
                hoaDonTheoNgay.Count.ToString();

            lblSoPhieu.Text =
                phieuTheoNgay.Count.ToString();

            lblDangXuLy.Text =
                phieuTheoNgay.Count(p =>
                    p.TrangThaiXuLy == "Đang xử lý").ToString();

            // Thống kê tình trạng phiếu
            lblChoPhanCong.Text =
                phieuTheoNgay.Count(p =>
                    p.TrangThaiXuLy == "Chờ phân công").ToString();

            lblSoDangXuLy.Text =
                phieuTheoNgay.Count(p =>
                    p.TrangThaiXuLy == "Đang xử lý").ToString();

            lblHoanThanh.Text =
                phieuTheoNgay.Count(p =>
                    p.TrangThaiXuLy == "Hoàn thành").ToString();

            // Hiển thị bảng chi tiết doanh thu
            var bangBaoCao = hoaDonTheoNgay
                .OrderByDescending(hd => hd.NgayLap)
                .Select(hd => new
                {
                    MaHD = hd.MaHD,
                    MaPhieu = hd.MaPhieu,
                    NgayLap = hd.NgayLap.ToString("dd/MM/yyyy"),
                    TongTien = hd.TongTien.ToString("N0"),
                    DaThanhToan = hd.DaThanhToan.ToString("N0"),
                    ConPhaiTra =
                        (hd.TongTien - hd.DaThanhToan).ToString("N0"),
                    TrangThaiThanhToan = hd.TrangThaiThanhToan
                })
                .ToList();

            dgvBaoCaoDoanhThu.DataSource = null;
            dgvBaoCaoDoanhThu.DataSource = bangBaoCao;

            if (dgvBaoCaoDoanhThu.Columns.Count > 0)
            {
                dgvBaoCaoDoanhThu.Columns["MaHD"].HeaderText =
                    "Mã hóa đơn";

                dgvBaoCaoDoanhThu.Columns["MaPhieu"].HeaderText =
                    "Mã phiếu";

                dgvBaoCaoDoanhThu.Columns["NgayLap"].HeaderText =
                    "Ngày lập";

                dgvBaoCaoDoanhThu.Columns["TongTien"].HeaderText =
                    "Tổng tiền";

                dgvBaoCaoDoanhThu.Columns["DaThanhToan"].HeaderText =
                    "Đã thanh toán";

                dgvBaoCaoDoanhThu.Columns["ConPhaiTra"].HeaderText =
                    "Còn phải trả";

                dgvBaoCaoDoanhThu.Columns["TrangThaiThanhToan"].HeaderText =
                    "Trạng thái thanh toán";
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
