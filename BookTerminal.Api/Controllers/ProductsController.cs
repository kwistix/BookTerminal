using BookTerminal.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookTerminal.Api.Controllers
{
    /// <summary>
    /// Контроллер для получения каталога товаров и справочника производителей.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly BookTerminalDbContext _context;

        public ProductsController(BookTerminalDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Возвращает полный список товаров с авторами, категориями и расчетом цены со скидкой.
        /// </summary>
        /// <returns>Список товаров для отображения в терминале.</returns>
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Category)
                .Include(p => p.ProductAuthors)
                    .ThenInclude(pa => pa.Author)
                .Select(p => new
                {
                    p.Article,
                    p.Title,
                    p.Price,
                    p.Discount,
                    FinalPrice = Math.Round(p.Price * (100 - p.Discount) / 100m, 2),
                    Manufacturer = p.Manufacturer != null ? p.Manufacturer.ManufacturerName : string.Empty,
                    Category = p.Category != null ? p.Category.CategoryName : string.Empty,
                    Authors = string.Join(", ", p.ProductAuthors.Select(pa => pa.Author!.AuthorName)),
                    p.Description,
                    Photo = string.IsNullOrEmpty(p.Photo) ? "picture.png" : p.Photo,
                    p.StockQuantity
                })
                .ToListAsync();

            return Ok(products);
        }

        /// <summary>
        /// Возвращает список всех производителей для фильтрации.
        /// </summary>
        /// <returns>Список наименований производителей.</returns>
        [HttpGet("manufacturers")]
        public async Task<IActionResult> GetManufacturers()
        {
            var list = await _context.Manufacturers
                .Select(m => m.ManufacturerName)
                .OrderBy(name => name)
                .ToListAsync();

            return Ok(list);
        }
    }
}
