using LAB06.DAL.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace LAB06.BUS
{
    public class LoaiSachService
    {
        // Lấy tất cả loại sách (Yêu cầu 2.3)
        public List<LoaiSach> GetAll()
        {
            using (var context = new QLSachModel())
            {
                return context.LoaiSach.ToList();
            }
        }
    
    public LoaiSach FindById(int maLoai)
        {
            using (var context = new QLSachModel())
            {
                return context.LoaiSach.FirstOrDefault(ls => ls.MaLoai == maLoai);
            }
        }

        // Thêm loại sách
        public void Add(LoaiSach ls)
        {
            using (var context = new QLSachModel())
            {
                context.LoaiSach.Add(ls);
                context.SaveChanges();
            }
        }

        // Cập nhật loại sách
        public void Update(LoaiSach ls)
        {
            using (var context = new QLSachModel())
            {
                context.Entry(ls).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        // Xóa loại sách
        public void Delete(int maLoai)
        {
            using (var context = new QLSachModel())
            {
                var loaiSach = context.LoaiSach.FirstOrDefault(ls => ls.MaLoai == maLoai);
                if (loaiSach != null)
                {
                    context.LoaiSach.Remove(loaiSach);
                    context.SaveChanges();
                }
            }
        }
    }
}