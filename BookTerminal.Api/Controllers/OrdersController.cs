using BookTerminal.Data.Context;
using BookTerminal.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookTerminal.Api.Controllers
{
    /// <summary>
    /// Контроллер для создания, просмотра и редактирования заказов.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly BookTerminalDbContext _context;

        public OrdersController(BookTerminalDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Создает новый заказ со статусом «новый» и случайным 3-значным кодом получения.
        /// </summary>
        /// <param name="request">Состав заказа и идентификатор клиента (null для гостя).</param>
        /// <returns>Данные созданного заказа для формирования талона.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (request.Items == null || !request.Items.Any())
                return BadRequest("Заказ не может быть пустым.");

            var pickupCode = Random.Shared.Next(100, 1000).ToString();

            var order = new Order
            {
                OrderDate = DateTime.Now,
                StatusId = 1, // Статус «новый»
                UserId = request.UserId,
                PickupCode = pickupCode,
                OrderItems = request.Items.Select(i => new OrderItem
                {
                    Article = i.Article,
                    Quantity = i.Quantity
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                order.OrderId,
                order.OrderDate,
                order.PickupCode
            });
        }

        /// <summary>
        /// Получает информацию о заказе по его номеру (для менеджера и администратора).
        /// </summary>
        /// <param name="id">Номер заказа.</param>
        /// <returns>Детали заказа, статус, дата доставки и ФИО клиента.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Status)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound("Заказ с указанным номером не найден.");

            return Ok(new
            {
                order.OrderId,
                order.OrderDate,
                order.DeliveryDate,
                order.StatusId,
                StatusName = order.Status?.StatusName,
                ClientFullName = order.User?.FullName ?? "Гость",
                Items = order.OrderItems.Select(oi => new
                {
                    oi.Article,
                    Title = oi.Product?.Title,
                    oi.Quantity
                })
            });
        }

        /// <summary>
        /// Обновляет статус заказа и дату доставки.
        /// </summary>
        /// <param name="id">Номер заказа.</param>
        /// <param name="request">Новые значения статуса и даты доставки.</param>
        /// <returns>Результат обновления.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] UpdateOrderRequest request)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound("Заказ не найден.");

            order.StatusId = request.StatusId;
            order.DeliveryDate = request.DeliveryDate;

            await _context.SaveChangesAsync();
            return Ok();
        }
    }

    public class CreateOrderRequest
    {
        public int? UserId { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public class OrderItemDto
    {
        public string Article { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class UpdateOrderRequest
    {
        public int StatusId { get; set; }
        public DateTime? DeliveryDate { get; set; }
    }
}
