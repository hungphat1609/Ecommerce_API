namespace Web_ban_hang.Models.ViewModels
{
    public class CartItemViewModel
    {
        public List<CartItemModel> CartItems { get; set; }

        public decimal GrandTotal { get; set; }
    }
}
