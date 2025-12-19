using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore; // for [Unicode] if you want to use it later

namespace CodeFirstAspCore.Models
{
    public class Student
    {
        public int Id { get; set; } // [Key] not needed

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Gender { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        [Range(0, 120)]
        public int Age { get; set; }
        public int Standard { get; set; } 
    }
}
