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
        public List<Department> Departments = new List<Department>()
        {
            new Department(){Id = 1, Name = "Human Resources", Description = "Hr Department", FloorNumber = 1},
            new Department(){Id = 2, Name = "Finance", Description = "Finance Department", FloorNumber = 2},
            new Department(){Id = 3, Name = "Development", Description = "Development Department", FloorNumber = 1},
        };
        [HttpGet("GetAll")]
        public ActionResult GetAll(String? Name)
        {
            //Quiry syntax
            var depByname=(from dep in Departments
                           where (Name==null||dep.Name==Name)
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

        [HttpGet("GetById")]
        public ActionResult GetById(long id) 
        {
            var depById= Departments.Where(x=> x.Id==id).OrderBy(x=>x.Id)
                .Select(x=> new DepartmentDTO 
                {
                    Name = x.Name,
                    Id = x.Id,
                    Description = x.Description,
                    FloorNumber = x.FloorNumber
                });
            return Ok(depById);
            
        }

        [HttpPost("Add")]
        public ActionResult Add(DepartmentDTO obj) //obj.id obj.name obj.descraiption obj.floornumber
        {
            var newDepartment = new Department
            {
                Id = (Departments.LastOrDefault()?.Id ?? 0)+1,
                Name = obj.Name,
                Description = obj.Description,
                FloorNumber = obj.FloorNumber
            };
            Departments.Add(newDepartment);
            return Ok(new DepartmentDTO
            {
                Id = newDepartment.Id,
                Name = newDepartment.Name,
                Description = newDepartment.Description,
                FloorNumber = newDepartment.FloorNumber
            });


            
        }
        [HttpPut("Update")]
        public ActionResult Update(DepartmentDTO obj) 
        {
            var department = Departments.FirstOrDefault(d => d.Id == obj.Id);
            if (department == null)
            {
                return NotFound($"Department with Id = {obj.Id} not found");
            }
            department.Name = obj.Name;
            department.Description = obj.Description;
            department.FloorNumber = obj.FloorNumber;

            return Ok(new DepartmentDTO
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                FloorNumber = department.FloorNumber
            });

        }
        [HttpDelete]
        public ActionResult Delete(long id)
        {
            var obj = Departments.FirstOrDefault(d => d.Id == id);
            if (obj == null)
            {
                return NotFound($"Department with Id = {obj.Id} not found");
            }
            Departments.Remove(obj);

            return Ok($"Department with Id = {id} has been deleted");
        }
    }
}
