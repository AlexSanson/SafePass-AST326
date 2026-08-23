using SQLite;

namespace SafePass.Models
{
    [Table("AccountItems")]
    public class AccountItems
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string UsernameOrReference { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public string PasswordKey { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
