using LAB06.BUS;
using LAB06.DAL.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LAN06.GUI
{
    public partial class frmLoaiSach : Form
    {
        private readonly LoaiSachService loaiSachService = new LoaiSachService();

        public frmLoaiSach()
        {
            InitializeComponent();
        }

        private void frmLoaiSach_Load(object sender, EventArgs e)
        {
            LoadLoaiSach();
        }

        private void LoadLoaiSach()
        {
            try
            {
                var listLoaiSach = loaiSachService.GetAll();
                BindGrid(listLoaiSach);
                ResetControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách: " + ex.Message);
            }
        }

        private void BindGrid(List<LoaiSach> listLoaiSach)
        {
            dgvLoaiSach.Rows.Clear();
            foreach (var ls in listLoaiSach)
            {
                int index = dgvLoaiSach.Rows.Add();
                dgvLoaiSach.Rows[index].Cells[colMaLoai.Index].Value = ls.MaLoai;
                dgvLoaiSach.Rows[index].Cells[colTenLoai.Index].Value = ls.TenLoai;
            }
        }

        private void ResetControls()
        {
            txtMaLoai.Text = ""; // Mã loại (INT) thường là tự tăng (Identity)
            txtMaLoai.Enabled = false; // Nên vô hiệu hóa nếu là tự tăng
            txtTenLoai.Text = "";
        }

        private void dgvLoaiSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoaiSach.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells[colMaLoai.Index].Value.ToString();
                txtTenLoai.Text = row.Cells[colTenLoai.Index].Value.ToString();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Tên loại không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào (Chỉ cần kiểm tra TenLoai)
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Tên loại không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenLoai.Focus(); // Đưa con trỏ vào ô Tên loại
                return;
            }

            try
            {
                // 2. Tạo đối tượng LoaiSach mới (KHÔNG gán MaLoai)
                LoaiSach ls = new LoaiSach()
                {
                    TenLoai = txtTenLoai.Text.Trim()
                    // MaLoai sẽ được CSDL tự động tạo (nếu là Identity)
                };

                // 3. Gọi Service để thêm
                loaiSachService.Add(ls); // Hàm này sẽ gọi context.SaveChanges()

                // 4. Thông báo và làm mới
                MessageBox.Show("Thêm loại sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLoaiSach(); // Tải lại DataGridView và Reset các TextBox
            }
            // 5. Bắt lỗi chi tiết
            catch (Exception ex)
            {
                // Cố gắng lấy lỗi gốc từ CSDL
                string errorMessage = ex.Message;
                Exception inner = ex.InnerException;
                while (inner != null)
                {
                    errorMessage += "\n --> " + inner.Message;
                    inner = inner.InnerException;
                }
                MessageBox.Show("Lỗi khi thêm loại sách:\n" + errorMessage, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                if (string.IsNullOrWhiteSpace(txtMaLoai.Text))
                {
                    MessageBox.Show("Vui lòng chọn loại sách cần sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int maLoai = int.Parse(txtMaLoai.Text);
                LoaiSach ls = loaiSachService.FindById(maLoai);
                if (ls == null)
                {
                    MessageBox.Show("Không tìm thấy loại sách này!");
                    return;
                }

                ls.TenLoai = txtTenLoai.Text.Trim();
                loaiSachService.Update(ls);
                MessageBox.Show("Cập nhật thành công!");
                LoadLoaiSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaLoai.Text))
                {
                    MessageBox.Show("Vui lòng chọn loại sách cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int maLoai = int.Parse(txtMaLoai.Text);
                DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa loại sách này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (dr == DialogResult.Yes)
                {
                    loaiSachService.Delete(maLoai);
                    MessageBox.Show("Xóa thành công!");
                    LoadLoaiSach();
                }
            }
            catch (Exception ex)
            {
                // Lỗi này thường xảy ra khi xóa loại sách đã có sách (vi phạm khóa ngoại)
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form này
        }

        private void frmLoaiSach_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void frmLoaiSach_Click(object sender, EventArgs e)
        {
            Point mousePos = this.PointToClient(Cursor.Position);

            // Kiểm tra xem vị trí chuột có nằm trong vùng của DataGridView không
            if (!dgvLoaiSach.Bounds.Contains(mousePos))
            {
                // Nếu click ra ngoài DataGridView, gọi hàm ResetControls
                ResetControls();
                // Bỏ chọn dòng hiện tại trên DataGridView (nếu muốn)
                dgvLoaiSach.ClearSelection();
            }
        }
    }
}