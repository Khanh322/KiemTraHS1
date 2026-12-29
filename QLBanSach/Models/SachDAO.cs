using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace QLBanSach.Models
{
    public class SachDAO : DataProvider
    {
        public List<Sach> getAll()
        {
            var ds = new List<Sach>();
            SqlConnection conn = getConnection();
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from Sach", conn);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                var sach = new Sach
                {
                    MaSach = int.Parse(rd["masach"].ToString()),
                    TenSach = rd["tensach"].ToString(),                   
                    Dongia = int.Parse(rd["dongia"].ToString()),                  
                    MaCD = int.Parse(rd["macd"].ToString()),
                    Hinh = rd["hinh"].ToString(),
                    KhuyenMai = bool.Parse(rd["khuyenmai"].ToString()),
                    NgayCapNhat = DateTime.Parse(rd["ngaycapnhat"].ToString())
                };
                ds.Add(sach);
            }
            return ds;
        }

        public List<Sach> laySachTheoChuDe(int macd)
        {
            var ds = new List<Sach>();
            //viết code code tại đây
            return ds;
        }

        // Tìm gần đúng theo tên; từ khoá rỗng thì trả về tất cả
        public List<Sach> laySachTheoTen(string tensach)
        {
            var ds = new List<Sach>();
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("select * from Sach where tensach like @tensach order by masach", conn);
                cmd.Parameters.AddWithValue("@tensach", "%" + tensach + "%");
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        ds.Add(new Sach
                        {
                            MaSach = (int)rd["masach"],
                            TenSach = rd["tensach"].ToString(),
                            Dongia = rd["dongia"] as int? ?? 0,
                            MaCD = rd["macd"] as int? ?? 0,
                            Hinh = rd["hinh"].ToString(),
                            KhuyenMai = rd["khuyenmai"] as bool? ?? false,
                            NgayCapNhat = rd["ngaycapnhat"] as DateTime? ?? DateTime.MinValue
                        });
                    }
                }
            }
            return ds;
        }

        // Chỉ cập nhật tên sách, đơn giá và khuyến mãi
        public int Update(Sach x)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("update Sach set tensach=@tensach, dongia=@dongia, khuyenmai=@khuyenmai where masach=@masach", conn);
                cmd.Parameters.AddWithValue("@tensach", x.TenSach);
                cmd.Parameters.AddWithValue("@dongia", x.Dongia);
                cmd.Parameters.AddWithValue("@khuyenmai", x.KhuyenMai);
                cmd.Parameters.AddWithValue("@masach", x.MaSach);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(Sach x)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("delete from sach where masach=@masach", conn);
                cmd.Parameters.AddWithValue("@masach", x.MaSach);
                return cmd.ExecuteNonQuery();
            }
        }
        public int Insert(Sach x)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("insert into Sach(tensach,dongia,macd,hinh,khuyenmai,ngaycapnhat)" +
                " values(@tensach,@dongia,@macd,@hinh,@khuyenmai,@ngaycapnhat)", conn);
                cmd.Parameters.AddWithValue("@tensach", x.TenSach);          
                cmd.Parameters.AddWithValue("@dongia", x.Dongia);
                cmd.Parameters.AddWithValue("@macd", x.MaCD);
                cmd.Parameters.AddWithValue("@hinh", x.Hinh);
                cmd.Parameters.AddWithValue("@khuyenmai", x.KhuyenMai);
                cmd.Parameters.AddWithValue("@ngaycapnhat", x.NgayCapNhat);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}