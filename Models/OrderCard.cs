namespace PixelShop.Models
{
    public sealed class OrderCard
    {
        public int OrderId { get; init; }

        public required string Article { get; init; }

        public required string StatusName { get; init; }

        public required string PickupAddress { get; init; }

        public DateTime OrderDate { get; init; }

        public DateTime IssueDate { get; init; }

        public string OrderDateText => OrderDate.ToString("dd.MM.yyyy");

        public string IssueDateText => IssueDate.ToString("dd.MM.yyyy");
    }
}
