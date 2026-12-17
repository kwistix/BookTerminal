namespace BookTerminal.Web.Models
{
    /// <summary>
    /// Модель товара для отображения на веб-странице каталога и подтверждения заказа.
    /// </summary>
    public class ProductWebModel
    {
        public string Article { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public byte Discount { get; set; }
        public decimal FinalPrice { get; set; }
        public string Manufacturer { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Authors { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Photo { get; set; } = "picture.png";
    }
}
