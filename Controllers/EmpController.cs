using WebAPI_EFCore_CodeFirst_Jquery.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI_EFCore_CodeFirst_Jquery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        EmpContext db;
        public EmpController(EmpContext db) {
            this.db = db;
        }
        public List<EmpModel> Get()
        {
            List<EmpModel> obj=db.Employee.ToList();
            return obj;
        }
    }
}
