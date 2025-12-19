using Microsoft.EntityFrameworkCore;

namespace CodeFirstAspCore.Models
{
    public class StudentDBContext:DbContext
    {
        //Constructor that accepts DbContextOptions and passes it to the base DbContext class
        public StudentDBContext(DbContextOptions<StudentDBContext> options) : base(options)
        {
        }

        //Represents the Students table in the database
        public DbSet<Student> Students => Set<Student>();
    }
}
