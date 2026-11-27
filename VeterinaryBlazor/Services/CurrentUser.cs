using VeterinaryAPI.Responses;

namespace VeterinaryBlazor.Services;

public class CurrentUser
{
    public EmployeeData? User { get; private set; }
    public event Action? Changed;

    public void SetUser(EmployeeData user)
    {
        User = user;
        Changed?.Invoke();
    }

    public void Clear()
    {
        User = null;
        Changed?.Invoke();
    }

    public string RoleName(string? role)
    {
        switch (role)
        {
            case "Admin":

                return "Администратор";
            case "Registrar":

                return "Регистратор";
            case "Doctor":

                return "Ветеринарный врач";
            default:

                return "";
        }
    }
}
