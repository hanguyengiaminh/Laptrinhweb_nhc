using System.ComponentModel.DataAnnotations;

namespace HaNguyenGiaMinh_4890_13.Models;

public sealed class EmployeeProfile
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string EmployeeCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(120)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(120)]
    public string Position { get; set; } = string.Empty;

    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    [MaxLength(250)]
    public string Address { get; set; } = string.Empty;

    public decimal BaseSalary { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
