using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB06.BUS
{
    public class SachReportViewModel
    {
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public int? NamXB { get; set; }
        public string MaLoai { get; set; } // Trường cần cho báo cáo
        public string ImagePath { get; set; } // Trường cần cho báo cáo
    }
}