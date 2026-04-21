using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Modal
{
    public class Holder
    {
        public int Id { get; set; }
        public string HolerName { get; set; }
        public string AccountType { get; set; }
        public int AccountStatus { get; set; }
        public bool ATM { get; set; }
        [ForeignKey("BnakId")]
        public int BankId { get; set; }
        public Bank? Bank { get; set; }
    }
}
