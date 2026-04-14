using System.ComponentModel.DataAnnotations;

namespace HaNguyenGiaMinh_4890_13.Models;

public sealed class EmploymentContract
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string ContractCode { get; set; } = string.Empty;

    [MaxLength(30)]
    public string EmployeeCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string EmployeeName { get; set; } = string.Empty;

    [MaxLength(80)]
    public string ContractType { get; set; } = string.Empty;

    public DateTime EffectiveDate { get; set; }

    public DateTime ExpirationDate { get; set; }

    public decimal Salary { get; set; }

    public decimal Allowance { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
