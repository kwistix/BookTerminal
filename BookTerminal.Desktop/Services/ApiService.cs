using BookTerminal.Desktop.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace BookTerminal.Desktop.Services
{
    /// <summary>
    /// Сервис взаимодействия оконного приложения с веб-API.
    /// </summary>
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            // Укажите порт, на котором запускается BookTerminal.Api (см. launchSettings.json)
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5207/")
            };
        }

        /// <summary>
        /// Получает список всех товаров из API.
        /// </summary>
        public async Task<List<ProductDisplayModel>> GetProductsAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<ProductDisplayModel>>("api/Products");
            return result ?? new List<ProductDisplayModel>();
        }

        /// <summary>
        /// Получает список производителей для фильтрации.
        /// </summary>
        public async Task<List<string>> GetManufacturersAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<string>>("api/Products/manufacturers");
            return result ?? new List<string>();
        }

        /// <summary>
        /// Выполняет авторизацию пользователя по логину и паролю.
        /// </summary>
        public async Task<AuthResponse?> LoginAsync(string login, string password)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", new { Login = login, Password = password });
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        /// <summary>
        /// Отправляет сформированный заказ в базу данных через API.
        /// </summary>
        public async Task<CreatedOrderResponse?> CreateOrderAsync(int? userId, List<CartItem> items)
        {
            var payload = new
            {
                UserId = userId,
                Items = items.Select(i => new { i.Product.Article, i.Quantity }).ToList()
            };

            var response = await _httpClient.PostAsJsonAsync("api/Orders", payload);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<CreatedOrderResponse>();
        }

        /// <summary>
        /// Получает данные заказа по номеру для менеджера/администратора.
        /// </summary>
        public async Task<OrderDetailsDto?> GetOrderByIdAsync(int orderId)
        {
            var response = await _httpClient.GetAsync($"api/Orders/{orderId}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<OrderDetailsDto>();
        }

        /// <summary>
        /// Обновляет статус заказа и дату доставки.
        /// </summary>
        public async Task<bool> UpdateOrderAsync(int orderId, int statusId, DateTime? deliveryDate)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Orders/{orderId}", new
            {
                StatusId = statusId,
                DeliveryDate = deliveryDate
            });
            return response.IsSuccessStatusCode;
        }
    }

    public class AuthResponse
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }

    public class CreatedOrderResponse
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string PickupCode { get; set; } = string.Empty;
    }

    public class OrderDetailsDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string ClientFullName { get; set; } = string.Empty;
    }
}
