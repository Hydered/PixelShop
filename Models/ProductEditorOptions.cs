namespace PixelShop.Models
{
    public sealed class ProductEditorOptions
    {
        public ProductEditorOptions(
            IReadOnlyList<string> categories,
            IReadOnlyList<string> manufacturers,
            IReadOnlyList<string> suppliers,
            IReadOnlyList<string> units)
        {
            Categories = categories;
            Manufacturers = manufacturers;
            Suppliers = suppliers;
            Units = units;
        }

        public IReadOnlyList<string> Categories { get; }

        public IReadOnlyList<string> Manufacturers { get; }

        public IReadOnlyList<string> Suppliers { get; }

        public IReadOnlyList<string> Units { get; }
    }
}
