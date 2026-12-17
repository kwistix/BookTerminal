using BookTerminal.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookTerminal.Web.Pages
{
    /// <summary>
    /// ћодель главной страницы со списком всех товаров.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public IndexModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public List<ProductWebModel> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            var client = _clientFactory.CreateClient("BookApi");
            var response = await client.GetFromJsonAsync<List<ProductWebModel>>("api/Products");
            if (response != null)
            {
                Products = response;
            }
        }
    }
}
