namespace HaNguyenGiaMinh_4890.ViewModels;

public class PhanAnhXuLyVm
{
    public int Id { get; set; }
    public string TieuDe { get; set; } = "";
    public DateTime ThoiGian { get; set; }
    public string NoiDung { get; set; } = "";

    public List<string> HinhAnhPaths { get; set; } = new();
    public string? VideoPath { get; set; }

    public string KetQua { get; set; } = "";
}