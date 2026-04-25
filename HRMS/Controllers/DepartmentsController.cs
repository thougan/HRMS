using HRMS.Dtos.Department;
using HRMS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        public static List<Department> Departments = new List<Department>()
        {
            new Department(){Id = 1, Name = "Human Resources", Description = "Hr Department", FloorNumber = 1},
            new Department(){Id = 2, Name = "Finance", Description = "Finance Department", FloorNumber = 2},
            new Department(){Id = 3, Name = "Development", Description = "Development Department", FloorNumber = 1},
        };
        [HttpGet("GetAll")]
        public ActionResult GetAll([FromQuery] SearchDepartmentDTO search)//id and name 
        {
            //Quiry syntax
            var depByname=(from dep in Departments
                           where (search.Name == null || dep.Name.ToUpper().Contains(search.Name.ToUpper())) 
                                                                    && 
                                               (search.FloorNumber == null || dep.FloorNumber == search.FloorNumber)
                           orderby dep.Id descending
                           select new DepartmentDTO 
                           {
                               Name = dep.Name,
                               Id = dep.Id,
                               Description = dep.Description,
                               FloorNumber = dep.FloorNumber
                                
                           }).ToList();
            return Ok(depByname);

        }

        [HttpGet("GetById/{id}")]
        public ActionResult GetById(long id) //id  and name 
        {
            var depById= Departments
                .Select(x=> new DepartmentDTO 
                {
                    Name = x.Name,
                    Id = x.Id,
                    Description = x.Description,
                    FloorNumber = x.FloorNumber
                }).FirstOrDefault(x => x.Id == id);
            if (depById == null)
            {
                return NotFound($"Department with Id = {id} not found");
            }
            return Ok(depById);
            
        }

        [HttpPost("Add")]
        public ActionResult Add(SaveDepartmentDTO obj) //obj.id obj.name obj.descraiption obj.floornumber
        {


            var newDepartment = new Department
            {
                Id = (Departments.LastOrDefault()?.Id ?? 0) + 1,
                Name = obj.Name,
                Description = obj.Description,
                FloorNumber = obj.FloorNumber
            };
            Departments.Add(newDepartment);
            return Ok();
        }
              

            
       
        [HttpPut("Update")]
        public ActionResult Update([FromQuery]SaveDepartmentDTO obj) 
        {
            var uppdatedEepartment = Departments.FirstOrDefault(d => d.Id == obj.Id);
            if (uppdatedEepartment == null)
            {
                return NotFound($"Department with Id = {obj.Id} not found");
            }
            uppdatedEepartment.Name = obj.Name;
            uppdatedEepartment.Description = obj.Description;
            uppdatedEepartment.FloorNumber = obj.FloorNumber;
            return Ok();

        }
        [HttpDelete]
        public ActionResult Delete(long deletedId)
        {
           var deletedDepartment = Departments.FirstOrDefault(d => d.Id == deletedId);
            if (deletedDepartment == null)
            {
                return NotFound($"Department with Id = {deletedId} not found");
            }
            Departments.Remove(deletedDepartment);
            return Ok($"Department with Id = {deletedId} has been deleted");
        }
    }
}
