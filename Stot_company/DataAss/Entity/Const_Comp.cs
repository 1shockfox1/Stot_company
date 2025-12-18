
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stot_company.DataAss.Entity
{
    public class Const_Comp
    {

        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdComp { get; set; }

        [Required]
        public string? Name_Comp { get; set; }
        [Required]
        public string? Work_Price { get; set; }

        [Required]
        public string? Location { get; set; }

        [Required]
        public int Quantity_Worker { get; set; }

        public int IdOrder { get; set; }
        
        public Order? Order { get; set; }

        public ICollection<Worker>? Workers { get; set; }

    }
}
