using HaNguyenGiaMinh_4890_13.Models;

namespace HaNguyenGiaMinh_4890_13.Models;

public sealed class HrDocumentDashboardViewModel
{
    public IReadOnlyList<EmployeeProfileItemViewModel> EmployeeProfiles { get; init; } = Array.Empty<EmployeeProfileItemViewModel>();
    public IReadOnlyList<EmploymentContractItemViewModel> EmploymentContracts { get; init; } = Array.Empty<EmploymentContractItemViewModel>();
    public IReadOnlyList<PayrollRecordItemViewModel> PayrollRecords { get; init; } = Array.Empty<PayrollRecordItemViewModel>();
    public string CurrentUserName { get; init; } = string.Empty;
    public int ProfileCount => EmployeeProfiles.Count;
    public int ContractCount => EmploymentContracts.Count;
    public int PayrollCount => PayrollRecords.Count;
    public decimal TotalBaseSalary => EmployeeProfiles.Sum(item => item.BaseSalary);
    public decimal TotalAllowance => EmploymentContracts.Sum(item => item.Allowance);
    public decimal TotalNetPayroll => PayrollRecords.Sum(item => item.NetAmount);
}
