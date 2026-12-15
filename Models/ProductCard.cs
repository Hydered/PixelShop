using System.Windows;
using System.Windows.Media;

namespace PixelShop.Models
{
    public sealed class ProductCard
    {
        public required int ProductId { get; init; }

        public required string Article { get; init; }

        public required string CategoryName { get; init; }

        public required string ProductName { get; init; }

        public required string Description { get; init; }

        public required string ManufacturerName { get; init; }

        public required string SupplierName { get; init; }

        public required string ManufacturerAndSupplier { get; init; }

        public required decimal Price { get; init; }

        public required int StockQuantity { get; init; }

        public required decimal DiscountPercent { get; init; }

        public required string SearchableText { get; init; }

        public required string OriginalPriceText { get; init; }

        public required string FinalPriceText { get; init; }

        public required string UnitText { get; init; }

        public required string StockText { get; init; }

        public required string DiscountText { get; init; }

        public required bool HasDiscount { get; init; }

        public required Brush CardBackground { get; init; }

        public required Brush OriginalPriceBrush { get; init; }

        public required TextDecorationCollection? OriginalPriceDecorations { get; init; }

        public required ImageSource? Photo { get; init; }
    }
}
