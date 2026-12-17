using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookTerminal.Data.Models
{
    /// <summary>
    /// Представляет товар (книгу) в каталоге терминала.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Уникальный артикул товара.
        /// </summary>
        [Key]
        public string Article { get; set; } = string.Empty;

        /// <summary>
        /// Наименование товара.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        public int UnitId { get; set; }

        /// <summary>
        /// Базовая цена товара без учета скидки.
        /// </summary>
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        public int ManufacturerId { get; set; }
        public int CategoryId { get; set; }

        /// <summary>
        /// Размер действующей скидки в процентах.
        /// </summary>
        public byte Discount { get; set; }

        /// <summary>
        /// Количество единиц товара на складе.
        /// </summary>
        public int StockQuantity { get; set; }

        /// <summary>
        /// Подробное описание товара.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Имя файла изображения товара.
        /// </summary>
        public string? Photo { get; set; }

        public Unit? Unit { get; set; }
        public Manufacturer? Manufacturer { get; set; }
        public Category? Category { get; set; }
        public ICollection<ProductAuthor> ProductAuthors { get; set; } = new List<ProductAuthor>();
    }
}
