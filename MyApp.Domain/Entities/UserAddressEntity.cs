namespace MyApp.Domain.Entities
{
    public class UserAddressEntity
    {
        public Guid? Id { get; set; }
        public int UserId { get; set; }
        public string Label { get; set; } = "Home";
        public string RecipientName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string? Landmark { get; set; }
        public string City { get; set; } = string.Empty;
        public string? State { get; set; }
        public string Pincode { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
    }
}
