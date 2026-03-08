using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace QuanLyBanHang
{
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
        }
        QLBHDbContext context = new QLBHDbContext();
        int id;
        private void LoadData()
        {
            dataGridView.AutoGenerateColumns = false;
            var hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                // Tính tổng tiền trực tiếp từ chi tiết hóa đơn
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => (double?)(ct.SoLuongBan * ct.DonGiaBan)) ?? 0,
                XemChiTiet = "Xem chi tiết"
            }).ToList();
            dataGridView.DataSource = hd;
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                if (chiTiet.ShowDialog() == DialogResult.OK)
                {
                    LoadData(); // Load lại sau khi thêm mới
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
                using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
                {
                    chiTiet.ShowDialog();
                    LoadData(); // Quan trọng: Phải load lại dữ liệu sau khi sửa
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!", "Thông báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
                var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này và toàn bộ chi tiết của nó không?",
                                            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        var hoaDon = context.HoaDon.Find(id);
                        if (hoaDon != null)
                        {
                            // Xóa các chi tiết trước (nếu database chưa cài đặt Cascade Delete)
                            var chiTiets = context.HoaDon_ChiTiet.Where(x => x.HoaDonID == id);
                            context.HoaDon_ChiTiet.RemoveRange(chiTiets);

                            context.HoaDon.Remove(hoaDon);
                            context.SaveChanges();
                            LoadData();
                            MessageBox.Show("Xóa thành công!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Giả sử bạn có một TextBox tên là txtTimKiem
            string keyword = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên khách hàng hoặc nhân viên cần tìm:", "Tìm kiếm");

            if (!string.IsNullOrEmpty(keyword))
            {
                var ketQua = context.HoaDon.Where(r => r.KhachHang.HoVaTen.Contains(keyword) ||
                                                     r.NhanVien.HoVaTen.Contains(keyword))
                    .Select(r => new DanhSachHoaDon
                    {
                        ID = r.ID,
                        HoVaTenNhanVien = r.NhanVien.HoVaTen,
                        HoVaTenKhachHang = r.KhachHang.HoVaTen,
                        NgayLap = r.NgayLap,
                        TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => (double?)(ct.SoLuongBan * ct.DonGiaBan)) ?? 0
                    }).ToList();
                dataGridView.DataSource = ketQua;
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách Hóa đơn ra Excel";
            saveFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
            saveFileDialog.FileName = "HoaDon_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Nhân viên", typeof(string));
                    table.Columns.Add("Khách hàng", typeof(string));
                    table.Columns.Add("Ngày lập", typeof(string));
                    table.Columns.Add("Tổng tiền", typeof(double));

                    // 1. Phải dùng đúng tên bảng liên kết là HoaDon_ChiTiet
                    var listHoaDon = context.HoaDon
                                            .Include(h => h.NhanVien)
                                            .Include(h => h.KhachHang)
                                            .Include(h => h.HoaDon_ChiTiet)
                                            .ToList();

                    foreach (var hd in listHoaDon)
                    {
                        // 2. Tính tổng tiền trực tiếp vì trong Model HoaDon của bạn không có cột TongTien
                        // Công thức này copy y hệt từ hàm LoadData của bạn để đảm bảo khớp số
                        double tongTienValue = hd.HoaDon_ChiTiet.Sum(ct => (double?)(ct.SoLuongBan * ct.DonGiaBan)) ?? 0;

                        table.Rows.Add(
                            hd.ID,
                            hd.NhanVien?.HoVaTen ?? "N/A",
                            hd.KhachHang?.HoVaTen ?? "N/A",
                            hd.NgayLap.ToString("dd/MM/yyyy") ?? "",
                            tongTienValue // <--- Số tiền sẽ hiện ở đây
                        );
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "HoaDon");

                        // 3. Định dạng số có dấu phân cách (1,000,000)
                        sheet.Column(5).Style.NumberFormat.Format = "#,##0";

                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    // Hiện lỗi chi tiết nếu có để dễ sửa
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng in yêu cầu thư viện ReportViewer hoặc Crystal Reports.", "Thông báo");
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Xử lý khi click vào cột "Xem chi tiết" (thường là cột cuối cùng)
            if (dataGridView.Columns[e.ColumnIndex].Name == "ChiTiet" && e.RowIndex >= 0)
            {
                btnSua_Click(null, null); // Tận dụng logic của nút sửa để xem/sửa
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            // Đọc dòng tiêu đề (dòng đầu tiên)
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo)
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                LoaiSanPham lsp = new LoaiSanPham();
                                lsp.TenLoai = r["TenLoai"].ToString();
                                context.LoaiSanPham.Add(lsp);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmHoaDon_Load(sender, e);
                        }
                        if (firstRow)
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}
