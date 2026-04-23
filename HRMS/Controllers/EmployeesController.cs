using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HRMS.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using HRMS.Dtos.Employees;

namespace HRMS.Controllers
{
    //Data annotation هذي تفيدني في الموقع بدل لا اكتب بكل مره اسم الكنترولر 
    //Data Annotation هذا مو كلاس عادي هذا كنترولر
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        /*
         CRUD
         C : Creat => Http Post
         R : Read  => Http Get
         U : Update => Http Put
         D : Delete => Http Delete
         */
        public static List<Employee> employees = new List<Employee>() 
        {
            new Employee(){Id=1,FirstName="yamen",LastName="beala" ,Email="yamen@gmail.com",Position="DEV" ,BirthDate= new DateTime(2000,1,25)},
            new Employee(){Id=2,FirstName="yazan",LastName="kamal" ,Email="yazan@gmail.com", Position="DEV" ,BirthDate= new DateTime(2001,2,24)},
            new Employee(){Id=3,FirstName="abood",LastName="yusef" , Position="MANGER" ,BirthDate= new DateTime(2002,2,24)},
            new Employee(){Id=3,FirstName="abood",LastName="yusef" , Position="MANGER" ,BirthDate= new DateTime(2002,2,24)},
            new Employee(){Id=3,FirstName="abood",LastName="yusef" , Position="MANGER" ,BirthDate= new DateTime(2002,2,24)},
            new Employee(){Id=3,FirstName="abood",LastName="yusef" , Position="MANGER" ,BirthDate= new DateTime(2002,2,24)},            new Employee(){Id=3,FirstName="abood",LastName="yusef" , Position="MANGER" ,BirthDate= new DateTime(2002,2,24)},
            new Employee(){Id=3,FirstName="abood",LastName="yusef" , Position="MANGER" ,BirthDate= new DateTime(2002,2,24)},
            new Employee(){Id=3,FirstName="abood",LastName="yusef" , Position="MANGER" ,BirthDate= new DateTime(2002,2,24)},
            new Employee(){Id=3,FirstName="abood",LastName="yusef" , Position="MANGER" ,BirthDate= new DateTime(2002,2,24)},

            new Employee(){Id=4,FirstName="Ahmad",LastName="Thougan" ,Position="HR" ,BirthDate= new DateTime(2003,2,24)}


        };
        /*
        Http Get             => CAN'T have a Rquest Body[FromBody] ONLY a PARAMETERs    [FromQuery]
        Htto Delete          => Can use both  [FromQuery] && [FromBody] BUT we will use [FromQuery]
        Http Post + Http Put => Can use both  [FromQuery] && [FromBody] BUT we will use [FromBody]
        Simple Data Types    => int,float,double,long,string,char ==> Query Parameter          => [FromQuery] => CAN Showe in Request URL
        Complix Data Types   => Objects,DTOS,Model                ==>Body Request (By Defualt) => [FromBody]  => NOT Showe in Requset URL
        Mthod Cann't Have Multiple Parameters Of Type [FromBody]
         */

        //Method -->API endpoind
        [HttpGet("GetByCriteria")]///api/Employees/GetByCriteria
        //The Data Notaation Have To Be Unic 
        public IActionResult GetByCriteria([FromQuery]SearchEmployeeDTO dto )//صيغه الداتا اللي هرجعها 
            // ? == nullabel
         

        {
         

                //qury syntax 
                var DevEmp =
                (from emp in employees
                 where (
                 (dto.Position==null || emp.Position.ToUpper().Contains(dto.Position.ToUpper()))
                                                     &&
                 (dto.Name == null || emp.FirstName.ToUpper().Contains(dto.Name.ToUpper())
))




                 orderby emp.Id
                 select new EmployeeDTO //DTO : Data Transfare Object 

                 {
                     Id = emp.Id,
                     FirstName = emp.FirstName,
                     LastName = emp.LastName,
                     BirthDate = emp.BirthDate,
                     Position = emp.Position,
                     Email = emp.Email
                     // Employee
                     // Return An Object From Employee 
                     //If we didint assign a prop it will use the defult value 
                 }).ToList();

            return Ok(DevEmp);
               

        }


        [HttpGet("GetById/{id}")]// id : part of URL 
        public IActionResult GetById(long? id) 
        {
            if (id == 0)
            {
                return BadRequest("Invaled inpute");
            }

            var emplyee = employees.FirstOrDefault(d => d.Id == id);
            //looping and return the first value | 
            //if there is no data found reurn null  
            if (emplyee == null)
            {
                return NotFound("No Data Found"); 
            }

            return Ok(
                //shift + alt + enter = full secrean mode 
                //ctrl + alt + L = view selution explorer 
                // sheft + esc = close selution 
                 
                new EmployeeDTO
                {

                    Id = emplyee.Id,
                    FirstName = emplyee.FirstName,
                    LastName = emplyee.LastName,
                    BirthDate = emplyee.BirthDate,
                    Position = emplyee.Position,
                    Email = emplyee.Email

                });
            
        }
        [HttpPost("Add")]
        public IActionResult Add(SaveEmployeeDTO dto) 
        {
            var newEmp = new Employee()
            {
                  Id = (employees.LastOrDefault()?.Id ?? 0)+1,//return the last id for the employees
                  FirstName = dto.FirstName,
                  LastName = dto.LastName,
                  BirthDate= dto.BirthDate,
                  Position = dto.Position,
                  Email = dto.Email


            };
            employees.Add(newEmp);
            return Ok(
                       $"New Employee Has been added " 
                     
                       

                );


        }
        [HttpPut("Update")]
        public IActionResult Update(SaveEmployeeDTO employeeDto) 
        {
            var updateEmp = employees.FirstOrDefault(d => d.Id == employeeDto.Id);
            if (updateEmp == null)
            {
                return NotFound();
            }
            updateEmp.BirthDate = employeeDto.BirthDate;
            updateEmp.Position = employeeDto.Position;
            updateEmp.FirstName = employeeDto.FirstName;
            updateEmp.LastName = employeeDto.LastName;
            updateEmp.Email = employeeDto.Email;
            return Ok();
        }

        [HttpDelete("Delete/{deletedId}")]
        public IActionResult Delete(long deletedId) 
        {
            var deleteEmployee = employees.FirstOrDefault(d=> d.Id == deletedId);
            if (deleteEmployee == null)
            {
                return NotFound("Emplyee Dosn't found");
            }
            employees.Remove(deleteEmployee);
            return Ok();
        }

    }
    


}
