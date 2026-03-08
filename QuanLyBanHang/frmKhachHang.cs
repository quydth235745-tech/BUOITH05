using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã khách hàng (dùng cho Sửa và Xóa)
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<KhachHang> kh = new List<KhachHang>();
            kh = context.KhachHang.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = kh;
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);
            // Tương tự cho txtDienThoai và txtDiaChi
            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    KhachHang kh = new KhachHang();
                    kh.HoVaTen = txtHoVaTen.Text;
                    kh.DienThoai = txtDienThoai.Text;
                    kh.DiaChi = txtDiaChi.Text;
                    context.KhachHang.Add(kh);
                    context.SaveChanges();
                }
                else
                {
                    KhachHang kh = context.KhachHang.Find(id);
                    if (kh != null)
                    {
                        kh.HoVaTen = txtHoVaTen.Text;
                        kh.DienThoai = txtDienThoai.Text;
                        kh.DiaChi = txtDiaChi.Text;
                        context.KhachHang.Update(kh);
                        context.SaveChanges();
                    }
                }
                frmKhachHang_Load(sender, e);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa khách hàng " + txtHoVaTen.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                KhachHang kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    context.KhachHang.Remove(kh);
                }
                context.SaveChanges();
                frmKhachHang_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmKhachHang_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Chọn tệp Excel";
                openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Mở file với quyền Read-Only để hạn chế lỗi "File being used"
                        using (var stream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            using (var workbook = new XLWorkbook(stream))
                            {
                                var worksheet = workbook.Worksheet(1);
                                // Bỏ qua dòng 1 (tiêu đề)
                                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                                foreach (var row in rows)
                                {
                                    // GIẢI QUYẾT LỖI LỆCH CỘT:
                                    // Nếu file Excel có STT ở cột A, thì:
                                    // Cột B (Cell 2) => Họ Tên
                                    // Cột C (Cell 3) => Điện Thoại
                                    // Cột D (Cell 4) => Địa Chỉ

                                    string hoTen = row.Cell(2).GetValue<string>().Trim();
                                    string sdt = row.Cell(3).GetValue<string>().Trim();
                                    string diaChi = row.Cell(4).GetValue<string>().Trim();

                                    if (!string.IsNullOrEmpty(hoTen))
                                    {
                                        KhachHang kh = new KhachHang
                                        {
                                            HoVaTen = hoTen,
                                            DienThoai = sdt,
                                            DiaChi = diaChi
                                        };
                                        context.KhachHang.Add(kh);
                                    }
                                }

                                context.SaveChanges();
                                MessageBox.Show("Nhập dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Load lại dữ liệu lên Grid ngay lập tức
                                dataGridView.DataSource = context.KhachHang.ToList();
                            }
                        }
                    }
                    catch (IOException)
                    {
                        MessageBox.Show("File Excel đang mở bởi chương trình khác. Vui lòng đóng file và thử lại!", "Lỗi truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = "DanhSachKhachHang.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.Data.DataTable table = new System.Data.DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Tên Khách Hàng", typeof(string));
                    table.Columns.Add("Điện Thoại", typeof(string));
                    table.Columns.Add("Địa Chỉ", typeof(string));

                    var list = context.KhachHang.ToList();
                    foreach (var kh in list)
                    {
                        table.Rows.Add(kh.ID, kh.HoVaTen, kh.DienThoai, kh.DiaChi);
                    }

                    using (var wb = new ClosedXML.Excel.XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add(table, "KhachHang");
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất danh sách khách hàng thành công!", "Thông báo");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
        private void LoadData()
        {
            try
            {
                // Lấy danh sách khách hàng từ database
                var listKhachHang = context.KhachHang.ToList();

                // Đổ vào DataGridView (giả sử tên grid là dgvKhachHang)
                dataGridView.DataSource = listKhachHang;

                // Tùy chỉnh tiêu đề cột cho đẹp (nếu cần)
                dataGridView.Columns["HoVaTen"].HeaderText = "Họ và Tên";
                dataGridView.Columns["DienThoai"].HeaderText = "Điện Thoại";
                dataGridView.Columns["DiaChi"].HeaderText = "Địa Chỉ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
            dataGridView.DataSource = context.KhachHang.ToList();
        }
    }
}
