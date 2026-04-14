using System.ComponentModel.DataAnnotations;

namespace HaNguyenGiaMinh_4890.Models
{
    public enum ChuyenNganh
    {
        CNPM, HTTT, ANM, TTNT, MMT
    }

    public class StudentRegisterVM
    {
        [Required(ErrorMessage = "Vui lòng nhập MSSV")]
        public string MSSV { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập Họ tên")]
        public string HoTen { get; set; } = "";

        [Range(0, 10, ErrorMessage = "Điểm TB phải từ 0 đến 10")]
        public double DiemTB { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chuyên ngành")]
        public ChuyenNganh ChuyenNganh { get; set; }
    }

    public class ThongKeCN
    {
        public ChuyenNganh ChuyenNganh { get; set; }
        public int SoLuong { get; set; }
    }
}
