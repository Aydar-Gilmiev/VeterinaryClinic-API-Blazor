namespace VeterinaryAPI.Responses;

public class ApiResult<T>
{
    public bool status { get; set; }

    public string message { get; set; } = "";

    public T? data { get; set; }
}
