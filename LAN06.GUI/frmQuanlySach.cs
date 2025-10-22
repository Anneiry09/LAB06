using LAB06.BUS;
using LAB06.DAL.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LAN06.GUI
{
    public partial class frmQuanlySach : Form
    {
        private readonly SachService sachService = new SachService();
        private readonly LoaiSachService loaiSachService = new LoaiSachService();
        private string tempImagePath = null;

        public frmQuanlySach()
        {
            InitializeComponent();
        }

        // Load Form (Yêu cầu 2.3)
        private void frmQuanlySach_Load(object sender, EventArgs e)
        {
            LoadFormControls();
        }

        private void LoadFormControls()
        {
            try
            {
                var listLoaiSach = loaiSachService.GetAll();
                FillLoaiSachCombobox(listLoaiSach);
                var listSach = sachService.GetAll();
                BindGrid(listSach);
                ResetControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void FillLoaiSachCombobox(List<LoaiSach> listLoaiSach)
        {
            this.cmbTheLoai.DataSource = listLoaiSach;
            this.cmbTheLoai.DisplayMember = "TenLoai";
            this.cmbTheLoai.ValueMember = "MaLoai";
        }

        private void BindGrid(List<Sach> listSach)
        {
            dgvSach.Rows.Clear();
            foreach (var s in listSach)
            {
                int index = dgvSach.Rows.Add();
                dgvSach.Rows[index].Cells[colMaSach.Index].Value = s.MaSach;
                dgvSach.Rows[index].Cells[colTenSach.Index].Value = s.TenSach;
                dgvSach.Rows[index].Cells[colNamXB.Index].Value = s.NamXB;
                dgvSach.Rows[index].Cells[colHinhAnh.Index].Value = s.HinhAnh;
                if (s.LoaiSach != null)
                {
                    dgvSach.Rows[index].Cells[colTheLoai.Index].Value = s.LoaiSach.TenLoai;
                }
            }
        }

        // Reset Controls (Yêu cầu 2.6.4)
        private void ResetControls()
        {
            txtMaSach.Text = "";
            txtMaSach.Enabled = true;
            txtTenSach.Text = "";
            txtNamXB.Text = "";
            if (cmbTheLoai.Items.Count > 0)
            {
                cmbTheLoai.SelectedIndex = 0;
            }
            picHinhAnh.Image = null;
            tempImagePath = null;
        }

        // Validate Input (Yêu cầu 2.6.1 & 2.6.2)
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) ||
                string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                string.IsNullOrWhiteSpace(txtNamXB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtMaSach.Text.Length != 6)
            {
                MessageBox.Show("Mã sách phải có 6 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!int.TryParse(txtNamXB.Text, out _))
            {
                MessageBox.Show("Năm xuất bản phải là một con số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        // Copy Ảnh (Yêu cầu 2.8.2)
        private string CopyImageToAppFolder(string sourceImagePath, string maSach)
        {
            try
            {
                string fileExtension = Path.GetExtension(sourceImagePath);
                string newFileName = maSach + fileExtension;
                string imageFolder = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(imageFolder))
                {
                    Directory.CreateDirectory(imageFolder);
                }
                string destinationImagePath = Path.Combine(imageFolder, newFileName);
                File.Copy(sourceImagePath, destinationImagePath, true);
                return newFileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message);
                return null;
            }
        }

        // Hiển thị Ảnh (Yêu cầu 2.4 & 2.8.3)
        private void ShowImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
            {
                picHinhAnh.Image = null;
                return;
            }
            try
            {
                string imageFolder = Path.Combine(Application.StartupPath, "Images");
                string imagePath = Path.Combine(imageFolder, imageName);
                if (File.Exists(imagePath))
                {
                    picHinhAnh.Image = Image.FromFile(imagePath);
                }
                else
                {
                    picHinhAnh.Image = null;
                }
            }
            catch (Exception)
            {
                picHinhAnh.Image = null;
            }
        }

        // "Chọn ảnh" Click (Yêu cầu 2.8.1)
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                tempImagePath = ofd.FileName;
                picHinhAnh.Image = Image.FromFile(tempImagePath);
            }
        }

        // GridView Cell Click (Yêu cầu 2.4)
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells[colMaSach.Index].Value.ToString();
                txtMaSach.Enabled = false;
                txtTenSach.Text = row.Cells[colTenSach.Index].Value.ToString();
                txtNamXB.Text = row.Cells[colNamXB.Index].Value.ToString();
                cmbTheLoai.Text = row.Cells[colTheLoai.Index].Value.ToString();
                string imageName = row.Cells[colHinhAnh.Index].Value?.ToString();
                ShowImage(imageName);
                tempImagePath = null;
            }
        }

        // Thêm (Yêu cầu 2.6)
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                string maSach = txtMaSach.Text.Trim();
                var sach = sachService.FindById(maSach);
                if (sach != null)
                {
                    MessageBox.Show("Mã sách này đã tồn tại! Vui lòng dùng chức năng Sửa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string tenFileAnh = null;
                if (tempImagePath != null)
                {
                    tenFileAnh = CopyImageToAppFolder(tempImagePath, maSach);
                    if (tenFileAnh == null) return;
                }

                sach = new Sach()
                {
                    MaSach = maSach,
                    TenSach = txtTenSach.Text.Trim(),
                    NamXB = int.Parse(txtNamXB.Text.Trim()),
                    MaLoai = (int)cmbTheLoai.SelectedValue,
                    HinhAnh = tenFileAnh
                };
                sachService.Add(sach);
                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFormControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        // Sửa (Yêu cầu 2.6)
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) || !txtMaSach.Enabled)
            {
                // Kiểm tra validate cho các trường còn lại
                if (string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                    string.IsNullOrWhiteSpace(txtNamXB.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một cuốn sách từ danh sách để sửa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string maSach = txtMaSach.Text.Trim();
                var sach = sachService.FindById(maSach);
                if (sach == null)
                {
                    MessageBox.Show("Không tìm thấy sách này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string tenFileAnh = sach.HinhAnh;
                if (tempImagePath != null)
                {
                    string fileMoi = CopyImageToAppFolder(tempImagePath, maSach);
                    if (fileMoi != null)
                    {
                        tenFileAnh = fileMoi;
                    }
                }

                sach.TenSach = txtTenSach.Text.Trim();
                sach.NamXB = int.Parse(txtNamXB.Text.Trim());
                sach.MaLoai = (int)cmbTheLoai.SelectedValue;
                sach.HinhAnh = tenFileAnh;

                sachService.Update(sach);
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFormControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
        }

        // Xóa (Yêu cầu 2.5)
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string maSach = txtMaSach.Text.Trim();
                if (string.IsNullOrWhiteSpace(maSach))
                {
                    MessageBox.Show("Vui lòng chọn sách cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var sach = sachService.FindById(maSach);
                if (sach == null)
                {
                    MessageBox.Show("Sách cần xóa không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa sách này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)
                {
                    sachService.Delete(maSach);
                    MessageBox.Show("Xóa thành công!");
                    LoadFormControls();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        // Tìm kiếm (Yêu cầu 2.7)
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                var listSach = sachService.Search(keyword);
                BindGrid(listSach);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }


        // ==== PHẦN MENU STRIP ĐÃ GỘP CẢ HAI BÀI ====

        // Yêu cầu 2.10.1 (Bài mới): Mở form Quản lý loại sách
        private void mnuQuanLyLoaiSach_Click(object sender, EventArgs e)
        {
            frmLoaiSach f = new frmLoaiSach();

            // Yêu cầu 2.9 (Bài mới): Đăng ký sự kiện FormClosed
            f.FormClosed += FrmLoaiSach_FormClosed;

            f.ShowDialog();
        }

        // Yêu cầu 2.9 (Bài mới): Hàm được gọi khi frmLoaiSach đóng lại
        private void FrmLoaiSach_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Tải lại danh sách loại sách vào ComboBox
            var listLoaiSach = loaiSachService.GetAll();
            FillLoaiSachCombobox(listLoaiSach);
        }

        // Yêu cầu 2.10.2 (Bài mới): Nút Thoát
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Yêu cầu (Bài cũ): Mở Form Thống kê

        private void mnuThongKeTheoNam_Click(object sender, EventArgs e)
        {
            frmThongKe f = new frmThongKe();
            f.Show(); // Mở form báo cáo
        }

        private void frmQuanlySach_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Hiển thị hộp thoại hỏi người dùng
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát không?", // Nội dung thông báo
                "Xác nhận thoát",                   // Tiêu đề hộp thoại
                MessageBoxButtons.YesNo,            // Hiển thị nút Yes và No
                MessageBoxIcon.Question);           // Hiển thị biểu tượng dấu hỏi

            // Kiểm tra xem người dùng đã nhấn nút No hay chưa
            if (result == DialogResult.No)
            {
                // Nếu nhấn No, hủy sự kiện đóng Form
                e.Cancel = true;
            }
            // Nếu nhấn Yes, Form sẽ tự động đóng (không cần làm gì thêm)
        }

        private void frmQuanlySach_Click(object sender, EventArgs e)
        {
            Point mousePos = this.PointToClient(Cursor.Position);

            // Kiểm tra xem vị trí chuột có nằm trong vùng của DataGridView không
            if (!dgvSach.Bounds.Contains(mousePos))
            {
                // Nếu click ra ngoài DataGridView, gọi hàm ResetControls
                ResetControls();
                // Bỏ chọn dòng hiện tại trên DataGridView (nếu muốn)
                dgvSach.ClearSelection();
            }
        }
    }
}