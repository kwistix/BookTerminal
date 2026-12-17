namespace BookTerminal.Data.Models
{
    /// <summary>
    /// Единица измерения товара.
    /// </summary>
    public class Unit
    {
        public int UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    /// <summary>
    /// Производитель (издательство).
    /// </summary>
    public class Manufacturer
    {
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    /// <summary>
    /// Категория товара.
    /// </summary>
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    /// <summary>
    /// Автор книги.
    /// </summary>
    public class Author
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public ICollection<ProductAuthor> ProductAuthors { get; set; } = new List<ProductAuthor>();
    }

    /// <summary>
    /// Связующая сущность между товаром и автором.
    /// </summary>
    public class ProductAuthor
    {
        public string Article { get; set; } = string.Empty;
        public int AuthorId { get; set; }

        public Product? Product { get; set; }
        public Author? Author { get; set; }
    }
}
