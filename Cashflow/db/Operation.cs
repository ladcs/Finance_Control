namespace Cashflow.Infrastructure.Persistence;

using System.ComponentModel.DataAnnotations;
public class Operation
{
    public int Id { get; set; }
    public int userId { get; set; }
    public int financialInstitutionId { get; set; }

    [MaxLength(100)] 
    public string? externalId { get; set; } = null!;
    public int operationType { get; set; }
    [MaxLength(500)] 
    public string? Description { get; set; } = null!;
    public DateTime operationDate { get; set; }
    public DateTime CreatedAt { get; set; }

    public decimal Value { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public User User { get; set; } = null!;

    public FinancialInstitution FinancialInstitution { get; set; } = null!;
}