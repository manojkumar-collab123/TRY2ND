using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Modal
{
    public class State
    {
        [Key]
        public int Id { get; set; }
        public string StateName { get; set; }
        public int Code { get; set; }
    }

}
