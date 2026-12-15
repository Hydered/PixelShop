namespace PixelShop.Models
{
    public sealed class ProductDetails
    {
        public int ProductId { get; init; }

        public required string Article { get; init; }

        public required string ProductName { get; init; }

        public required string CategoryName { get; init; }

        public required string Description { get; init; }

        public required string ManufacturerName { get; init; }

        public required string SupplierName { get; init; }

        public required decimal Price { get; init; }

        public required string UnitName { get; init; }

        public required int StockQuantity { get; init; }

        public required decimal DiscountPercent { get; init; }

        public string? PhotoPath { get; init; }
    }
}
