using System;
using System.Collections.Generic;
using System.Linq;

class TQT
{
    // Property
    public string MaSV { get; set; }
    public string HoTen { get; set; }
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; }
    public string Email { get; set; }
    public string SoDienThoai { get; set; }
    public string NganhHoc { get; set; }
    public double DiemTB { get; set; }
    public string TrangThai { get; set; }

    public static int SoLuong = 0;

    public TQT()
    {
        SoLuong++;
    }

    public TQT(string ma, string ten, DateTime ns, string gt,
               string email, string sdt, string nganh,
               double diem, string trangthai)
    {
        MaSV = ma;
        HoTen = ten;
        NgaySinh = ns;
        GioiTinh = gt;
        Email = email;
        SoDienThoai = sdt;
        NganhHoc = nganh;
        DiemTB = diem;
        TrangThai = trangthai;
        SoLuong++;
    }

    public void HienThi()
    {
        Console.WriteLine(
            $"{MaSV,-10} {HoTen,-20} {NgaySinh:dd/MM/yyyy,-12} " +
            $"{GioiTinh,-8} {NganhHoc,-15} {DiemTB,-6} {TrangThai}"
        );
    }
}

class Program
{
    static List<TQT> ds = new List<TQT>();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int chon;

        do
        {
            Console.WriteLine("\n========== QUẢN LÝ SINH VIÊN ==========");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Hiển thị danh sách");
            Console.WriteLine("3. Tìm sinh viên theo mã");
            Console.WriteLine("4. Tìm gần đúng theo họ tên");
            Console.WriteLine("5. Cập nhật sinh viên");
            Console.WriteLine("6. Xóa sinh viên");
            Console.WriteLine("7. Sắp xếp theo họ tên");
            Console.WriteLine("8. Sắp xếp theo điểm trung bình");
            Console.WriteLine("9. Hiển thị sinh viên ĐTB >= 8");
            Console.WriteLine("10. Hiển thị sinh viên điểm cao nhất");
            Console.WriteLine("11. Tính ĐTB toàn bộ sinh viên");
            Console.WriteLine("12. Thống kê theo ngành");
            Console.WriteLine("13. Thống kê theo trạng thái");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");

            chon = int.Parse(Console.ReadLine()!);

            switch (chon)
            {
                case 1:
                    Them();
                    break;

                case 2:
                    HienThi();
                    break;

                case 3:
                    TimTheoMa();
                    break;

                case 4:
                    TimTheoTen();
                    break;

                case 5:
                    CapNhat();
                    break;

                case 6:
                    Xoa();
                    break;

                case 7:
                    ds = ds.OrderBy(x => x.HoTen).ToList();
                    Console.WriteLine("Đã sắp xếp theo họ tên!");
                    HienThi();
                    break;

                case 8:
                    ds = ds.OrderByDescending(x => x.DiemTB).ToList();
                    Console.WriteLine("Đã sắp xếp theo điểm!");
                    HienThi();
                    break;

                case 9:
                    SinhVienGioi();
                    break;

                case 10:
                    DiemCaoNhat();
                    break;

                case 11:
                    TinhDiemTB();
                    break;

                case 12:
                    ThongKeNganh();
                    break;

                case 13:
                    ThongKeTrangThai();
                    break;

                case 0:
                    Console.WriteLine("Thoát chương trình!");
                    break;

                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    break;
            }

        } while (chon != 0);
    }

    static void Them()
    {
        Console.WriteLine("\n===== THÊM SINH VIÊN =====");

        Console.Write("Mã sinh viên: ");
        string ma = Console.ReadLine()!;

        if (ds.Any(x => x.MaSV == ma))
        {
            Console.WriteLine("Mã sinh viên đã tồn tại!");
            return;
        }

        Console.Write("Họ tên: ");
        string ten = Console.ReadLine()!;

        if (string.IsNullOrWhiteSpace(ten))
        {
            Console.WriteLine("Họ tên không được rỗng!");
            return;
        }

        Console.Write("Ngày sinh (dd/MM/yyyy): ");
        DateTime ns = DateTime.Parse(Console.ReadLine()!);

        Console.Write("Giới tính: ");
        string gt = Console.ReadLine()!;

        Console.Write("Email: ");
        string email = Console.ReadLine()!;

        Console.Write("Số điện thoại: ");
        string sdt = Console.ReadLine()!;

        Console.Write("Ngành học: ");
        string nganh = Console.ReadLine()!;

        Console.Write("Điểm trung bình: ");
        double diem = double.Parse(Console.ReadLine()!);

        if (diem < 0 || diem > 10)
        {
            Console.WriteLine("Điểm phải từ 0 đến 10!");
            return;
        }

        Console.Write("Trạng thái học tập: ");
        string trangthai = Console.ReadLine()!;

        TQT sv = new TQT(
            ma, ten, ns, gt, email,
            sdt, nganh, diem, trangthai
        );

        ds.Add(sv);

        Console.WriteLine("Thêm sinh viên thành công!");
    }

    static void HienThi()
    {
        Console.WriteLine("\n===== DANH SÁCH SINH VIÊN =====");

        if (ds.Count == 0)
        {
            Console.WriteLine("Danh sách trống!");
            return;
        }

        foreach (TQT sv in ds)
        {
            sv.HienThi();
        }
    }

    static void TimTheoMa()
    {
        Console.Write("\nNhập mã sinh viên: ");
        string ma = Console.ReadLine()!;

        TQT? sv = ds.FirstOrDefault(x => x.MaSV == ma);

        if (sv != null)
            sv.HienThi();
        else
            Console.WriteLine("Không tìm thấy sinh viên!");
    }

    static void TimTheoTen()
    {
        Console.Write("\nNhập tên cần tìm: ");
        string ten = Console.ReadLine()!;

        var ketQua = ds.Where(x =>
            x.HoTen.Contains(
                ten,
                StringComparison.OrdinalIgnoreCase
            ));

        if (!ketQua.Any())
        {
            Console.WriteLine("Không tìm thấy sinh viên!");
            return;
        }

        foreach (TQT sv in ketQua)
        {
            sv.HienThi();
        }
    }

    static void CapNhat()
    {
        Console.Write("\nNhập mã sinh viên cần cập nhật: ");
        string ma = Console.ReadLine()!;

        TQT? sv = ds.FirstOrDefault(x => x.MaSV == ma);

        if (sv == null)
        {
            Console.WriteLine("Không tìm thấy sinh viên!");
            return;
        }

        Console.Write("Họ tên mới: ");
        sv.HoTen = Console.ReadLine()!;

        Console.Write("Ngày sinh mới (dd/MM/yyyy): ");
        sv.NgaySinh = DateTime.Parse(Console.ReadLine()!);

        Console.Write("Giới tính mới: ");
        sv.GioiTinh = Console.ReadLine()!;

        Console.Write("Email mới: ");
        sv.Email = Console.ReadLine()!;

        Console.Write("Số điện thoại mới: ");
        sv.SoDienThoai = Console.ReadLine()!;

        Console.Write("Ngành học mới: ");
        sv.NganhHoc = Console.ReadLine()!;

        Console.Write("Điểm TB mới: ");
        double diem = double.Parse(Console.ReadLine()!);

        if (diem < 0 || diem > 10)
        {
            Console.WriteLine("Điểm không hợp lệ!");
            return;
        }

        sv.DiemTB = diem;

        Console.Write("Trạng thái mới: ");
        sv.TrangThai = Console.ReadLine()!;

        Console.WriteLine("Cập nhật thành công!");
    }

    static void Xoa()
    {
        Console.Write("\nNhập mã sinh viên cần xóa: ");
        string ma = Console.ReadLine()!;

        TQT? sv = ds.FirstOrDefault(x => x.MaSV == ma);

        if (sv == null)
        {
            Console.WriteLine("Không tồn tại sinh viên!");
            return;
        }

        ds.Remove(sv);

        Console.WriteLine("Xóa thành công!");
    }

    static void SinhVienGioi()
    {
        Console.WriteLine("\n===== SINH VIÊN ĐTB >= 8 =====");

        var kq = ds.Where(x => x.DiemTB >= 8);

        foreach (TQT sv in kq)
        {
            sv.HienThi();
        }
    }

    static void DiemCaoNhat()
    {
        if (ds.Count == 0)
        {
            Console.WriteLine("Danh sách trống!");
            return;
        }

        double max = ds.Max(x => x.DiemTB);

        Console.WriteLine($"\n===== SINH VIÊN ĐIỂM CAO NHẤT: {max} =====");

        foreach (TQT sv in ds.Where(x => x.DiemTB == max))
        {
            sv.HienThi();
        }
    }

    static void TinhDiemTB()
    {
        if (ds.Count == 0)
        {
            Console.WriteLine("Danh sách trống!");
            return;
        }

        double dtb = ds.Average(x => x.DiemTB);

        Console.WriteLine($"ĐTB toàn bộ sinh viên: {dtb:F2}");
    }

    static void ThongKeNganh()
    {
        Console.WriteLine("\n===== THỐNG KÊ THEO NGÀNH =====");

        var kq = ds.GroupBy(x => x.NganhHoc);

        foreach (var nhom in kq)
        {
            Console.WriteLine(
                $"{nhom.Key}: {nhom.Count()} sinh viên"
            );
        }
    }

    static void ThongKeTrangThai()
    {
        Console.WriteLine("\n===== THỐNG KÊ THEO TRẠNG THÁI =====");

        var kq = ds.GroupBy(x => x.TrangThai);

        foreach (var nhom in kq)
        {
            Console.WriteLine(
                $"{nhom.Key}: {nhom.Count()} sinh viên"
            );
        }
    }
}