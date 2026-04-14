using HaNguyenGiaMninh_4890bai7.Models;

namespace HaNguyenGiaMninh_4890bai7.ViewModels;

public class StoreIndexViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = [];

    public IReadOnlyList<Category> Categories { get; set; } = [];

    public string? Keyword { get; set; }

    public int? CategoryId { get; set; }

    public int CurrentPage { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }

    public int TotalItems { get; set; }
}
