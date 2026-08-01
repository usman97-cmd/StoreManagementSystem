namespace StoreManagementSystem.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }

        public string CustomerName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public string Address { get; set; } = null!;


        // Navigation Property
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
