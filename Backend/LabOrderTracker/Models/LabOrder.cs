namespace LabOrdersApi.Models;

public class LabOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string PatientName { get; set; } = string.Empty;
    public TestType TestType { get; set; }
    public Priority Priority { get; set; }
    public DateTime CollectionDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}