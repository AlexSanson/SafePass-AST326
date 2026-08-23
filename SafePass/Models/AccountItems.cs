namespace SafePass.Models
{
    public class AccountItems
    {
        public int ID { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string UsernameOrReference { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public string Key { get; set; } = string.Empty;
    }
}
