namespace LabOrdersApi.DTOs;

public class CreateOrderRequest
{
    public string? PatientName { get; set; }
    public string? TestType { get; set; }
    public string? Priority { get; set; }
    public string? CollectionDate { get; set; }
}