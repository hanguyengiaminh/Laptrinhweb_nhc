namespace HaNguyenGiaMinh_4890.Models;

public enum TrangThaiPhanAnh
{
    ChuaXuLy = 0,
    DaXuLy = 1
}

public class PhanAnh
{
    public int Id { get; set; }
    public string TieuDe { get; set; } = "";
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string NoiDung { get; set; } = "";

    public TrangThaiPhanAnh TrangThai { get; set; } = TrangThaiPhanAnh.ChuaXuLy;
    public string? KetQua { get; set; }

    public List<string> ImagePaths { get; set; } = new();
    public string? VideoPath { get; set; }
}