namespace Cashflow.Models.DTO;

public class OperationCreateDTO
{
    public required decimal Value { get; set; }
    public  string? Description { get; set; }
    public required DateTime Date { get; set; }
    public string? FinancialInstitutionName { get; set; }
    public required int OperationType { get; set; }
}