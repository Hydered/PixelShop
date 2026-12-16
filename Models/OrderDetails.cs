namespace PixelShop.Models
{
    public sealed class OrderDetails
    {
        public int OrderId { get; init; }

        public required string Article { get; init; }

        public required string StatusName { get; init; }

        public required string PickupAddress { get; init; }

        public DateTime OrderDate { get; init; }

        public DateTime IssueDate { get; init; }
    }
}
