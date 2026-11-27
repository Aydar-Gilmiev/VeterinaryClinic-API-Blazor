using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using VeterinaryAPI.Requests;
using VeterinaryAPI.Responses;
using VeterinaryBlazor.Services;

namespace VeterinaryBlazor.ApiRequest;

public class ApiRequest
{
    private readonly HttpClient _httpClient;
    private readonly CurrentUser _currentUser;

    public ApiRequest(HttpClient httpClient, CurrentUser currentUser)
    {
        _httpClient = httpClient;
        _currentUser = currentUser;
    }

    public async Task<ApiResult<T>> Send<T>(HttpMethod method, string url, object? body = null)
    {
        if (url != "auth" && _currentUser.User != null)
        {
            var separator = url.Contains('?') ? "&" : "?";
            url = url + separator + "userId=" + _currentUser.User.User_Id;
        }

        using var request = new HttpRequestMessage(method, url);

        if (body != null)
        {
            request.Content = JsonContent.Create(body);
        }

        try
        {
            using var response = await _httpClient.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.Unauthorized && url != "auth")
            {
                _currentUser.Clear();
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResult<T>>();

            if (result == null)
            {
                return new ApiResult<T>
                {
                    message = "Пустой ответ сервера"
                };
            }

            if (!result.status && string.IsNullOrWhiteSpace(result.message))
            {
                result.message = "Проверьте заполнение обязательных полей и формат введённых данных.";
            }

            return result;
        }
        catch (HttpRequestException)
        {
            return new ApiResult<T>
            {
                message = "Не удалось подключиться к API. Проверьте, запущен ли сервер."
            };
        }
        catch (TaskCanceledException)
        {
            return new ApiResult<T>
            {
                message = "Сервер не ответил вовремя. Обновите данные перед повтором операции."
            };
        }
        catch (JsonException)
        {
            return new ApiResult<T>
            {
                message = "Не удалось прочитать ответ сервера"
            };
        }
    }

    public async Task<ApiResult<EmployeeData>> Authorize(AuthRequest request)
    {
        return await Send<EmployeeData>(HttpMethod.Post, "auth", request);
    }

    public async Task<ApiResult<T>> Get<T>(string url)
    {
        return await Send<T>(HttpMethod.Get, url);
    }

    public async Task<ApiResult<T>> Post<T>(string url, object? body = null)
    {
        return await Send<T>(HttpMethod.Post, url, body);
    }

    public async Task<ApiResult<T>> Put<T>(string url, object body)
    {
        return await Send<T>(HttpMethod.Put, url, body);
    }

    public async Task<ApiResult<bool>> Delete(string url)
    {
        return await Send<bool>(HttpMethod.Delete, url);
    }
}
