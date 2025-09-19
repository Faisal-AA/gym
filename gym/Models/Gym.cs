using System.ComponentModel.DataAnnotations;

namespace gym.Models
{
    public class Gym
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public string City { get; set; }
        [Required]
        public string LocationInfo { get; set; }
        [Required]
        public string Contact { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string ManagerName { get; set; }
    }
}
