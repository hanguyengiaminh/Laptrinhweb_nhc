using System.ComponentModel.DataAnnotations;

namespace HaNguyenGiaMinh_4890_13.Models;

public sealed class PayrollRecord
{
    public int Id { get; set; }

    [MaxLength(20)]
    public string PayrollPeriod { get; set; } = string.Empty;

    [MaxLength(30)]
    public string EmployeeCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string EmployeeName { get; set; } = string.Empty;

    public decimal WorkingDays { get; set; }

    public decimal OvertimeHours { get; set; }

    public decimal Bonus { get; set; }

    public decimal Deduction { get; set; }

    public decimal NetAmount { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = string.Empty;

    public DateTime GeneratedAt { get; set; } = DateTime.Now;
}
