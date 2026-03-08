using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Drawing; // Thư viện để dùng SolidBrush và Graphics

namespace QuanLyBanHang
{
    public partial class frmSanPham : Form
    {
        public frmSanPham()
        {
            InitializeComponent();
        }
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã sản phẩm (dùng cho Sửa và Xóa)
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net10.0-windows", "Images");

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        public void LayLoaiSanPhamVaoComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";
        }
        public void LayHangSanXuatVaoComboBox()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";

        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;
            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID", false, DataSourceUpdateMode.Never);
            // Tương tự đối với cboHangSanXuat
            cboHangSanXuat.DataBindings.Clear();


            cboHangSanXuat.DataBindings.Add("SelectedValue", bindingSource, "HangSanXuatID", false, DataSourceUpdateMode.Never);

            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "TenSanPham", false, DataSourceUpdateMode.Never);
            // Tương tự đối với txtMoTa
            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);
            // Tương tự đối với numDonGia
            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh", true); // Thêm true để kích hoạt formatting

            hinhAnh.Format += (s, ev) =>
            {
                // Kiểm tra nếu e.Value null hoặc rỗng thì không xử lý
                if (ev.Value == null || string.IsNullOrWhiteSpace(ev.Value.ToString()))
                {
                    ev.Value = ""; // Hoặc đường dẫn đến một ảnh mặc định "no-image.png"
                }
                else
                {
                    ev.Value = Path.Combine(imagesFolder, ev.Value.ToString());
                }
            };

            picHinhAnh.DataBindings.Add(hinhAnh);
            dataGridView.DataSource = bindingSource;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            // Sửa trong btnSua_Click và btnXoa_Click
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa sản phẩm " + txtTenSanPham.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
                   DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["STT"].Value.ToString());
                SanPham sp = context.SanPham.Find(id);
                if (sp != null)
                {
                    context.SanPham.Remove(sp);
                }
                context.SaveChanges();
                frmSanPham_Load(sender, e);
            }
        }
        List<string> selectedImages = new List<string>();
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLoaiSanPham.Text))
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboHangSanXuat.Text))
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    string fileName = "";

                    // XỬ LÝ ẢNH TRƯỚC KHI LƯU DB
                    if (picHinhAnh.Image != null)
                    {
                        // Nếu là thêm mới hoặc đổi ảnh, tạo tên file duy nhất
                        fileName = Guid.NewGuid().ToString() + ".jpg";
                        string savePath = Path.Combine(imagesFolder, fileName);

                        // Tạo bản sao để lưu, tránh lỗi file in use
                        using (Bitmap bmp = new Bitmap(picHinhAnh.Image))
                        {
                            // Giải phóng PictureBox tạm thời để ghi file
                            picHinhAnh.Image = null;
                            bmp.Save(savePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                        }
                        // Nạp lại để hiển thị
                        picHinhAnh.Image = LoadImageNoLock(savePath);
                    }

                    if (xuLyThem)
                    {
                        SanPham sp = new SanPham();
                        sp.TenSanPham = txtTenSanPham.Text;
                        sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                        sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                        sp.SoLuong = (int)numSoLuong.Value;
                        sp.DonGia = (int)numDonGia.Value;
                        sp.MoTa = txtMoTa.Text;
                        sp.HinhAnh = fileName;

                        context.SanPham.Add(sp);
                    }
                    else // Cập nhật (Sửa)
                    {
                        var sp = context.SanPham.Find(id);
                        if (sp != null)
                        {
                            sp.TenSanPham = txtTenSanPham.Text;
                            sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                            sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                            sp.SoLuong = (int)numSoLuong.Value;
                            sp.DonGia = (int)numDonGia.Value;
                            sp.MoTa = txtMoTa.Text;
                            sp.HinhAnh = fileName;
                            if (!string.IsNullOrEmpty(fileName))
                            {
                                sp.HinhAnh = fileName;
                            }
                        }
                    }

                    context.SaveChanges(); // Sẽ chạy tốt vì ID đã là Identity
                    MessageBox.Show("Lưu thành công!");
                    frmSanPham_Load(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private Image LoadImageNoLock(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            try
            {
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    return Image.FromStream(stream);
                }
            }
            catch { return null; }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmSanPham_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                string path = Path.Combine(imagesFolder, e.Value.ToString());
                if (File.Exists(path))
                {
                    using (Image image = Image.FromFile(path))
                    {
                        e.Value = new Bitmap(image, 24, 24);
                    }
                }
            }
        }


        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh sản phẩm";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                string ext = Path.GetExtension(openFileDialog.FileName);
                string fileSavePath = Path.Combine(imagesFolder, fileName.GenerateSlug() + ext);
                File.Copy(openFileDialog.FileName, fileSavePath, true);
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["STT"].Value.ToString());
                SanPham sp = context.SanPham.Find(id);
                sp.HinhAnh = fileName.GenerateSlug() + ext;
                context.SanPham.Update(sp);
                context.SaveChanges();
                frmSanPham_Load(sender, e);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboLoaiSanPham.Text = "";
            cboHangSanXuat.Text = "";
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
        }

        private void txtTenSanPham_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnXoay_Click(object sender, EventArgs e)
        {
            if (picHinhAnh.Image != null)
            {
                // Xoay ảnh 90 độ
                picHinhAnh.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                picHinhAnh.Invalidate(); // Vẽ lại giao diện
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
                                SanPham sp = new SanPham
                                {
                                    TenSanPham = r["Tên Sản Phẩm"].ToString(),
                                    LoaiSanPhamID = context.LoaiSanPham.FirstOrDefault(l => l.TenLoai == r["Phân loại"].ToString())?.ID ?? 0,
                                    HangSanXuatID = context.HangSanXuat.FirstOrDefault(h => h.TenHangSanXuat == r["Hàng sản xuất"].ToString())?.ID ?? 0,
                                    SoLuong = int.TryParse(r["Số Lượng"].ToString(), out int soLuong) ? soLuong : 0,
                                    DonGia = (int)(decimal.TryParse(r["Đơn Giá (VNĐ)"].ToString(), out decimal donGia) ? donGia : 0)
                                };
                                context.SanPham.Add(sp);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmSanPham_Load(sender, e);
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

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = "DanhSachSanPham.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Tạo cấu trúc bảng khớp với DataGridView của bạn
                    DataTable table = new DataTable();
                    table.Columns.Add("Mã SP", typeof(int));
                    table.Columns.Add("Phân loại", typeof(string));
                    table.Columns.Add("Hàng sản xuất", typeof(string));
                    table.Columns.Add("Tên Sản Phẩm", typeof(string));
                    table.Columns.Add("Số Lượng", typeof(int));
                    table.Columns.Add("Đơn Giá (VNĐ)", typeof(double));

                    var list = context.SanPham.ToList();
                    foreach (var sp in list)
                    {
                        table.Rows.Add(
                            sp.ID,
                            sp.LoaiSanPham?.TenLoai,
                            sp.HangSanXuat?.TenHangSanXuat,
                            sp.TenSanPham,
                            sp.SoLuong,
                            Convert.ToDouble(sp.DonGia)
                        );
                    }

                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add(table, "SanPham");

                        // 1. Trang trí tiêu đề (Dòng 1)
                        var header = ws.Range(1, 1, 1, 6);
                        header.Style.Font.Bold = true;
                        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9EAD3"); // Màu xanh lá nhạt
                        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // 2. Định dạng cột Đơn Giá có dấu phân cách nghìn (1,000,000)
                        ws.Column(6).Style.NumberFormat.Format = "#,##0";

                        // 3. Kẻ khung (Borders) cho toàn bộ bảng dữ liệu
                        var dataRange = ws.RangeUsed();
                        dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                        // 4. Tự động căn chỉnh độ rộng cột theo nội dung
                        ws.Columns().AdjustToContents();

                        wb.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất danh mục sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }

        private void dataGridView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string stt = (e.RowIndex + 1).ToString();

            // Khởi tạo bút vẽ với màu chữ của Header
            using (SolidBrush b = new SolidBrush(dataGridView.RowHeadersDefaultCellStyle.ForeColor))
            {
                // Vẽ chuỗi ký tự vào cột đầu trang (Row Header)
                e.Graphics.DrawString(stt, e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }
    }
    public static class StringExtensions
        {
            public static string GenerateSlug(this string phrase)
            {
                string str = phrase.ToLower();
                // Thay thế các ký tự đặc biệt và khoảng trắng
                str = System.Text.RegularExpressions.Regex.Replace(str, @"[^a-z0-9\s-]", "");
                str = System.Text.RegularExpressions.Regex.Replace(str, @"\s+", " ").Trim();
                str = str.Replace(" ", "-");
                return str;
            }
        }
    }
