using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stot_company.DataAss.Entity
{
    public class Order
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int IdOrder { get; set; }

        [Required]
        public string? Name_Order { get; set; }

        [Required]
        public DateTime Date_Order { get; set; }

        
        [Required]
        public int Price { get; set; }

        public int IdClient { get; set; }
        public Client? Client { get; set; }

        public ICollection<Const_Comp>? Const_Comps { get; set; }

    }
}
