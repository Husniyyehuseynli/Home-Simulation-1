using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_1.Entities
{
    public class Position : BaseEntity
    {
        [Required]
        [MaxLength(30)]
        public string Name { get; set; }

        public List<Employee>? Employees { get; set; }
    }
}