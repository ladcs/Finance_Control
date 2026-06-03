using System.ComponentModel.DataAnnotations;

namespace Cashflow.db;
public class Operation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FinancialInstitutionId { get; set; }

    public string? ExternalId { get; set; } = null!;
    public int OperationType { get; set; }
    public string? Description { get; set; } = null!;
    public DateTime OperationDate { get; set; }
    public DateTime CreatedAt { get; set; }

    public decimal Value { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public User User { get; set; } = null!;

    public FinancialInstitution FinancialInstitution { get; set; } = null!;
}