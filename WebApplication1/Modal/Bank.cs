using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Modal
{
    public class Bank
    {
        [Key]
        public int Id { get; set; }
        public string BankName { get; set; }
        public string BankType { get; set; }
        [ForeignKey("StateId")]
        public int StateId { get; set; }
        public State? State { get; set; }
    }
}
