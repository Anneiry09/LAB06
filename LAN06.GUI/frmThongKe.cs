using LAB06.BUS; // Đảm bảo có dòng này
using LAB06.DAL.Models;
using Microsoft.Reporting.WinForms;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LAN06.GUI
{
    public partial class frmThongKe : Form
    {
        private readonly SachService sachService = new SachService();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                var listSach = sachService.GetAllSortedByYear();
                string imageFolder = Path.Combine(Application.StartupPath, "Images");

                // **** THAY ĐỔI QUAN TRỌNG: Select vào lớp ViewModel ****
                var reportData = listSach.Select(s => new SachReportViewModel // Sử dụng lớp mới
                {
                    MaSach = s.MaSach,
                    TenSach = s.TenSach,
                    NamXB = s.NamXB,
                    MaLoai = (s.MaLoai != null) ? s.LoaiSach.TenLoai : "N/A",
                    ImagePath = !string.IsNullOrEmpty(s.HinhAnh) && File.Exists(Path.Combine(imageFolder, s.HinhAnh))
                                ? @"file:///" + Path.Combine(imageFolder, s.HinhAnh)
                                : null
                }).ToList();
                // **** KẾT THÚC THAY ĐỔI ****

                this.reportViewer1.LocalReport.ReportEmbeddedResource = "LAN06.GUI.rptSachTheoNam.rdlc";
                this.reportViewer1.LocalReport.EnableExternalImages = true;

                // Tên "DataSet1" vẫn giữ nguyên, nhưng nguồn dữ liệu giờ là List<SachReportViewModel>
                ReportDataSource rds = new ReportDataSource("DataSet1", reportData);

                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.DataSources.Add(rds);

                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}