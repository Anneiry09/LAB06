using LAB06.DAL.Models;
using System.Collections.Generic;
using System.Data.Entity; // Cần thêm để dùng .Include()
using System.Linq;

namespace LAB06.BUS
{
    public class SachService
    {
        // Lấy tất cả sách, kèm theo thông tin Loại Sách (Yêu cầu 2.3)
        public List<Sach> GetAll()
        {
            using (var context = new QLSachModel())
            {
                // .Include() để tải thông tin LoaiSach liên quan
                return context.Sach.Include(s => s.LoaiSach).ToList();
            }
        }

        // Tìm sách theo Mã Sách
        public Sach FindById(string maSach)
        {
            using (var context = new QLSachModel())
            {
                return context.Sach.FirstOrDefault(s => s.MaSach == maSach);
            }
        }

        // Thêm sách (Yêu cầu 2.6)
        public void Add(Sach s)
        {
            using (var context = new QLSachModel())
            {
                context.Sach.Add(s);
                context.SaveChanges();
            }
        }

        // Cập nhật sách (Yêu cầu 2.6)
        public void Update(Sach s)
        {
            using (var context = new QLSachModel())
            {
                // Đánh dấu đối tượng là đã bị sửa đổi
                context.Entry(s).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        // Xóa sách (Yêu cầu 2.5)
        public void Delete(string maSach)
        {
            using (var context = new QLSachModel())
            {
                var sach = context.Sach.FirstOrDefault(s => s.MaSach == maSach);
                if (sach != null)
                {
                    context.Sach.Remove(sach);
                    context.SaveChanges();
                }
            }
        }

        // Tìm kiếm (Yêu cầu 2.7)
        public List<Sach> Search(string keyword)
        {
            using (var context = new QLSachModel())
            {
                string keywordLower = keyword.ToLower();
                // Tìm theo Mã, Tên, hoặc Năm XB
                return context.Sach.Include(s => s.LoaiSach)
                    .Where(s => s.MaSach.ToLower().Contains(keywordLower) ||
                                s.TenSach.ToLower().Contains(keywordLower) ||
                                s.NamXB.ToString().Contains(keyword))
                    .ToList();
            }
        }

        // Lấy danh sách cho báo cáo (Yêu cầu 2.8)
        public List<Sach> GetAllSortedByYear()
        {
            using (var context = new QLSachModel())
            {
                return context.Sach.Include(s => s.LoaiSach)
                                     .OrderByDescending(s => s.NamXB) // Sắp xếp giảm dần theo năm XB
                                     .ToList();
            }
        }
    }
}