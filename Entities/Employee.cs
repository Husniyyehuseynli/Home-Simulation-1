using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_1.Entities
{
    public class Employee : BaseEntity
    {
        [Required]
        [MaxLength(30)]
      
            public string Name { get; set; }
            public string Surname { get; set; }

            public int PositionId { get; set; }
            public Position Position { get; set; }

            public string ImageUrl { get; set; }
        }
    }