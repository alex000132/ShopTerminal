using ShoppingTerminal.Data.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace ShoppingTerminal.WPF.Services;

public class ApiService
{
    private readonly HttpClient _client =
        new();

    private const string BaseUrl =
        "https://localhost:5001/api/";

    public async Task<List<Product>>
        GetProductsAsync()
    {
        return await _client
            .GetFromJsonAsync<List<Product>>
            (BaseUrl + "Products")
            ?? [];
    }
}