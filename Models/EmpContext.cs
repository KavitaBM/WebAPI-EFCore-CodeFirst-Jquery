using Microsoft.EntityFrameworkCore;

namespace WebAPI_EFCore_CodeFirst_Jquery.Models
{
    public class EmpContext:DbContext
    {
        public EmpContext(DbContextOptions options):base(options) { }   

        public DbSet<EmpModel> Employee {  get; set; }
    }
}
