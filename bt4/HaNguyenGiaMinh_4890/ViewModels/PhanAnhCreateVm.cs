using Microsoft.AspNetCore.Http;

namespace HaNguyenGiaMinh_4890.ViewModels;

public class PhanAnhCreateVm
{
    public int Id { get; set; }
    public string TieuDe { get; set; } = "";
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string NoiDung { get; set; } = "";

    public List<IFormFile> HinhAnh { get; set; } = new(); // max 3
    public IFormFile? Video { get; set; }                // max 30MB
}