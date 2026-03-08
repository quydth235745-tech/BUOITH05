using BCrypt.Net;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;
using ClosedXML.Excel;


namespace QuanLyBanHang
{
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
            cboQuyenHan.Items.Add("Quản trị");
            cboQuyenHan.Items.Add("Nhân viên");
        }
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã nhân viên (dùng cho Sửa và Xóa)
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
                MessageBox.Show("Vui lòng nhập họ và tên nhân viên?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                MessageBox.Show("Vui lòng nhập tên đăng nhập?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboQuyenHan.Text))
                MessageBox.Show("Vui lòng chọn quyền hạn cho nhân viên?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                        MessageBox.Show("Vui lòng nhập mật khẩu?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                    {
                        NhanVien nv = new NhanVien();
                        nv.HoVaTen = txtHoVaTen.Text;
                        nv.DienThoai = txtDienThoai.Text;
                        nv.DiaChi = txtDiaChi.Text;
                        nv.TenDangNhap = txtTenDangNhap.Text;
                        nv.MatKhau = BC.HashPassword(txtMatKhau.Text); // Mã hóa mật khẩu
                        nv.QuyenHan = cboQuyenHan.SelectedIndex == 0 ? true : false;
                        context.NhanVien.Add(nv);
                        context.SaveChanges();
                    }
                }
                else // Trường hợp Sửa
                {
                    var nv = context.NhanVien.Find(id);
                    if (nv != null)
                    {
                        nv.HoVaTen = txtHoVaTen.Text;
                        nv.DienThoai = txtDienThoai.Text;
                        nv.DiaChi = txtDiaChi.Text;
                        nv.TenDangNhap = txtTenDangNhap.Text;
                        nv.QuyenHan = cboQuyenHan.SelectedIndex == 0;

                        // Nếu có nhập mật khẩu mới thì mới mã hóa và lưu
                        if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                        {
                            nv.MatKhau = BC.HashPassword(txtMatKhau.Text);
                        }

                        context.SaveChanges();
                        MessageBox.Show("Cập nhật thành công!");
                    }
                }
                frmNhanVien_Load(sender, e);
            }
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            // 1. Chuẩn bị dữ liệu
            var listNV = context.NhanVien.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listNV;

            // 2. Gán nguồn cho Grid trước
            dataGridView.DataSource = bindingSource;

            // 3. Thiết lập ComboBox (Nếu trong Constructor đã có thì không cần đoạn này)
            if (cboQuyenHan.Items.Count == 0)
            {
                cboQuyenHan.Items.Add("Quản trị"); // Index 0
                cboQuyenHan.Items.Add("Nhân viên"); // Index 1
            }

            // 4. Thực hiện Binding cho các control
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", true, DataSourceUpdateMode.Never);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", true, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", true, DataSourceUpdateMode.Never);

            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap", true, DataSourceUpdateMode.Never);

            cboQuyenHan.DataBindings.Clear();
            // Chế độ Never để tránh việc tự động đổi giá trị khi chưa nhấn Lưu
            cboQuyenHan.DataBindings.Add("SelectedIndex", bindingSource, "QuyenHan", true, DataSourceUpdateMode.Never);

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.Text = "";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                NhanVien nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                }
                context.SaveChanges();
                frmNhanVien_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhanVien_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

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
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var rows = worksheet.RowsUsed();

                        int count = 0;
                        // Bỏ qua dòng 1 (Tiêu đề), bắt đầu đọc từ dòng 2
                        foreach (var row in rows.Skip(1))
                        {
                            NhanVien nv = new NhanVien();

                            // Sử dụng Index (số thứ tự cột) để an toàn tuyệt đối
                            // Cột A là Cell(1), B là Cell(2), ...
                            nv.HoVaTen = row.Cell(1).Value.ToString().Trim();
                            nv.DienThoai = row.Cell(2).Value.ToString().Trim();
                            nv.DiaChi = row.Cell(3).Value.ToString().Trim();
                            nv.TenDangNhap = row.Cell(4).Value.ToString().Trim();

                            // Mật khẩu mặc định: 123456
                            nv.MatKhau = BC.HashPassword("123456");

                            // Xử lý Quyền hạn thông minh (hiểu cả Admin, Quản trị, hoặc True)
                            string qhValue = row.Cell(5).Value.ToString().Trim().ToLower();
                            nv.QuyenHan = (qhValue == "admin" || qhValue == "quản trị" || qhValue == "true");

                            context.NhanVien.Add(nv);
                            count++;
                        }

                        context.SaveChanges();
                        MessageBox.Show($"Đã nhập thành công {count} nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Load lại dữ liệu lên Grid
                        frmNhanVien_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi định dạng file hoặc dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        IXLWorksheet worksheet = workbook.Worksheets.Add("NhanVien");
                        // Đọc tiêu đề từ DataGridView
                        for (int i = 0; i < dataGridView.Columns.Count; i++)
                            worksheet.Cell(1, i + 1).Value = dataGridView.Columns[i].HeaderText;
                        // Đọc nội dung từ DataGridView
                        for (int i = 0; i < dataGridView.Rows.Count; i++)
                            for (int j = 0; j < dataGridView.Columns.Count; j++)
                                worksheet.Cell(i + 2, j + 1).Value = dataGridView.Rows[i].Cells[j].Value?.ToString() ?? "";
                        workbook.SaveAs(saveFileDialog.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

       

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            if (dataGridView.Columns[e.ColumnIndex].Name == "QuyenHan" && e.Value != null)
            {
                bool quyenHan = (bool)e.Value;
                e.Value = quyenHan ? "Admin" : "Nhân viên";
                e.FormattingApplied = true;
            }

        }
    }
}
