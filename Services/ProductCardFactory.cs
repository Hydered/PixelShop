using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PixelShop.Models;

namespace PixelShop.Services
{
    public static class ProductCardFactory
    {
        private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");
        private static readonly Brush NormalBackground = Freeze(Color.FromRgb(255, 255, 255));
        private static readonly Brush DiscountBackground = Freeze(Color.FromRgb(0xD9, 0xEA, 0xD3));
        private static readonly Brush EmptyStockBackground = Freeze(Color.FromRgb(0xD9, 0xD9, 0xD9));
        private static readonly Brush RegularPriceBrush = Freeze(Color.FromRgb(0, 0, 0));
        private static readonly Brush OldPriceBrush = Freeze(Color.FromRgb(0xC0, 0x00, 0x00));

        public static ProductCard Create(
            int productId,
            string article,
            string categoryName,
            string productName,
            string description,
            string manufacturerName,
            string supplierName,
            decimal price,
            string unitName,
            int stockQuantity,
            decimal discountPercent,
            string? photoPath)
        {
            bool hasDiscount = discountPercent > 0m;
            decimal finalPrice = Math.Round(
                price * (100m - discountPercent) / 100m,
                2,
                MidpointRounding.AwayFromZero);

            Brush background = NormalBackground;
            // Нулевой остаток важнее подсветки скидки.
            if (stockQuantity == 0)
            {
                background = EmptyStockBackground;
            }
            else if (discountPercent > 20m)
            {
                background = DiscountBackground;
            }

            ProductCard card = new ProductCard
            {
                ProductId = productId,
                Article = article,
                CategoryName = categoryName,
                ProductName = productName,
                Description = description,
                ManufacturerName = manufacturerName,
                SupplierName = supplierName,
                ManufacturerAndSupplier = manufacturerName + "; " + supplierName,
                Price = price,
                StockQuantity = stockQuantity,
                DiscountPercent = discountPercent,
                SearchableText = string.Join(
                    " ",
                    article,
                    categoryName,
                    productName,
                    description,
                    manufacturerName,
                    supplierName,
                    price.ToString("N2", RussianCulture),
                    unitName,
                    stockQuantity.ToString(RussianCulture),
                    discountPercent.ToString("0.##", RussianCulture)),
                OriginalPriceText = price.ToString("N2", RussianCulture),
                FinalPriceText = finalPrice.ToString("N2", RussianCulture),
                UnitText = "; " + unitName,
                StockText = "Количество на складе: " + stockQuantity.ToString(RussianCulture),
                DiscountText = discountPercent.ToString("0.##", RussianCulture) + "%",
                HasDiscount = hasDiscount,
                CardBackground = background,
                OriginalPriceBrush = hasDiscount ? OldPriceBrush : RegularPriceBrush,
                OriginalPriceDecorations = hasDiscount ? TextDecorations.Strikethrough : null,
                Photo = LoadPhoto(photoPath),
            };
            return card;
        }

        public static ImageSource? LoadPhoto(string? photoPath)
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrWhiteSpace(photoPath))
            {
                string relativePath = photoPath.Replace('/', Path.DirectorySeparatorChar);
                ImageSource? productPhoto = TryLoad(Path.Combine(baseDirectory, relativePath));
                if (productPhoto != null)
                {
                    return productPhoto;
                }
            }

            return TryLoad(Path.Combine(baseDirectory, "picture.png"));
        }

        private static ImageSource? TryLoad(string fullPath)
        {
            if (!File.Exists(fullPath))
            {
                return null;
            }

            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
            bitmap.DecodePixelWidth = 300;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }

        private static SolidColorBrush Freeze(Color color)
        {
            SolidColorBrush brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
