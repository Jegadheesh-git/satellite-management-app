using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SatelliteManagementAPI.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }

        public List<TaskItem> Tasks { get; set; }
        public List<Todo> Todos { get; set; }
    }
}
