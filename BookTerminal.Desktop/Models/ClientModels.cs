using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BookTerminal.Desktop.Models
{
    /// <summary>
    /// Модель товара для отображения в интерфейсе терминала.
    /// </summary>
    public class ProductDisplayModel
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
        public int StockQuantity { get; set; }

        /// <summary>
        /// Заголовок карточки согласно макету: Наименование товара, Автор.
        /// </summary>
        public string HeaderText => string.IsNullOrWhiteSpace(Authors) ? Title : $"{Title}, {Authors}";

        /// <summary>
        /// Путь к изображению товара с подстановкой заглушки при отсутствии файла.
        /// </summary>
        public ImageSource ImageSource
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagePath = Path.Combine(baseDir, "Resources", "Images", Photo);
                string fallbackPath = Path.Combine(baseDir, "Resources", "picture.png");

                string targetPath = File.Exists(imagePath) ? imagePath : fallbackPath;
                if (!File.Exists(targetPath))
                    return new BitmapImage();

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(targetPath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
        }
    }

    /// <summary>
    /// Позиция в текущем заказе пользователя.
    /// </summary>
    public class CartItem : INotifyPropertyChanged
    {
        private int _quantity;
        public ProductDisplayModel Product { get; set; } = null!;

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalItemPrice));
            }
        }

        public decimal TotalItemPrice => Product.FinalPrice * Quantity;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    /// <summary>
    /// Статическое хранилище текущего заказа (требование п. 8 ТЗ).
    /// </summary>
    public static class CurrentOrderSession
    {
        public static List<CartItem> Items { get; } = new();

        /// <summary>
        /// Добавляет товар в заказ или увеличивает его количество на 1.
        /// </summary>
        public static void AddProduct(ProductDisplayModel product)
        {
            var existing = Items.FirstOrDefault(i => i.Product.Article == product.Article);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                Items.Add(new CartItem { Product = product, Quantity = 1 });
            }
        }

        public static void Clear() => Items.Clear();
    }
}
