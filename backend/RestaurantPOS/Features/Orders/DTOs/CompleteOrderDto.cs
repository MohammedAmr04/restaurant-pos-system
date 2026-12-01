namespace RestaurantPOS.Features.Orders
{
    public class CompleteOrderDto
    {
        public string PaymentMethod { get; set; }
        public decimal PaidAmount { get; set; }
        // Older clients omit this field, so null preserves the existing print behavior.
        public bool? PrintReceipt { get; set; }
    }
}
