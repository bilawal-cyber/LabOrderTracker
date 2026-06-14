namespace LabOrdersApi.DTOs;

public class OrderResponse
{
    public Guid Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string TestType { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime CollectionDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public object? Errors { get; set; }

    public static ApiResponse<T> Ok(T data) =>
        new() { Success = true, Data = data };

    public static ApiResponse<T> Fail(object errors) =>
        new() { Success = false, Errors = errors };
}