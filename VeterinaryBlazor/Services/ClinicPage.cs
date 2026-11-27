using Microsoft.AspNetCore.Components;
using VeterinaryAPI.Responses;

namespace VeterinaryBlazor.Services;

public class ClinicPage : ComponentBase
{
    [Inject]
    protected ApiRequest.ApiRequest ApiRequest { get; set; } = null!;
    [Inject]
    protected CurrentUser CurrentUser { get; set; } = null!;
    [Inject]
    protected NavigationManager Navigation { get; set; } = null!;
    protected string errorMessage = "";
    protected string successMessage = "";
    protected bool busy;
    protected bool loading = true;
    protected bool IsAdmin
    {
        get
        {
            return CurrentUser.User?.Role == "Admin";
        }
    }

    protected bool IsRegistrar
    {
        get
        {
            return CurrentUser.User?.Role == "Registrar";
        }
    }

    protected bool IsDoctor
    {
        get
        {
            return CurrentUser.User?.Role == "Doctor";
        }
    }

    protected bool RequireLogin()
    {
        if (CurrentUser.User != null)
        {
            return true;
        }

        Navigation.NavigateTo("/login");

        return false;
    }

    protected bool Accept<T>(ApiResult<T> result)
    {
        if (result.status)
        {
            return true;
        }

        errorMessage = result.message;

        if (CurrentUser.User == null)
        {
            Navigation.NavigateTo("/login");
        }

        return false;
    }
}
