namespace PixelShop.Models
{
    public sealed class OrderEditorOptions
    {
        public OrderEditorOptions(
            IReadOnlyList<string> statuses,
            IReadOnlyList<string> pickupAddresses)
        {
            Statuses = statuses;
            PickupAddresses = pickupAddresses;
        }

        public IReadOnlyList<string> Statuses { get; }

        public IReadOnlyList<string> PickupAddresses { get; }
    }
}
