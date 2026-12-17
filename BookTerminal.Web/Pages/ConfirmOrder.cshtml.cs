using BookTerminal.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookTerminal.Web.Pages
{
    /// <summary>
    /// Страница подтверждения и отправки заказа выбранного товара.
    /// </summary>
    public class ConfirmOrderModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public ConfirmOrderModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty]
        public string Article { get; set; } = string.Empty;

        [BindProperty]
        public int Quantity { get; set; } = 1;

        public ProductWebModel? SelectedProduct { get; set; }

        public async Task<IActionResult> OnGetAsync(string article)
        {
            if (string.IsNullOrEmpty(article))
                return RedirectToPage("/Index");

            var client = _clientFactory.CreateClient("BookApi");
            var products = await client.GetFromJsonAsync<List<ProductWebModel>>("api/Products");
            SelectedProduct = products?.FirstOrDefault(p => p.Article == article);

            if (SelectedProduct == null)
                return RedirectToPage("/Index");

            Article = SelectedProduct.Article;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Quantity < 1)
                Quantity = 1;

            var client = _clientFactory.CreateClient("BookApi");
            var payload = new
            {
                UserId = (int?)null,
                Items = new[]
                {
                    new { Article = Article, Quantity = Quantity }
                }
            };

            var response = await client.PostAsJsonAsync("api/Orders", payload);
            if (response.IsSuccessStatusCode)
            {
                var created = await response.Content.ReadFromJsonAsync<CreatedOrderResult>();
                TempData["OrderSuccess"] = $"Заказ №{created?.OrderId} успешно оформлен! Ваш код получения: {created?.PickupCode}";
            }

            return RedirectToPage("/Index");
        }

        private class CreatedOrderResult
        {
            public int OrderId { get; set; }
            public string PickupCode { get; set; } = string.Empty;
        }
    }
}
