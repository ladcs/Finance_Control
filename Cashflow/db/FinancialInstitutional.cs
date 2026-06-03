namespace Cashflow.Infrastructure.Persistence;

using System.ComponentModel.DataAnnotations;
public class FinancialInstitution
{
    public int Id { get; set; }

    [MaxLength(100)] 
    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public ICollection<Operation> Operations { get; set; }
        = new List<Operation>();
}