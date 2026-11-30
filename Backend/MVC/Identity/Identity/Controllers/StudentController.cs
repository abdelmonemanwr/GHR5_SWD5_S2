using Identity.Models;
using Identity.Repositories.Abstraction;
using Identity.Repositories.Implementation;
using Identity.ViewModel.Students;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Identity.Controllers
{
    public class StudentController : Controller
    {
        // Method(Student s)
        // Method(IStudent s)
        //private readonly IStudentRepository studentRepository;

        private readonly IGenericRepository<Student> studentRepository;

        public StudentController(IGenericRepository<Student> studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            int totalCount = await studentRepository.GetTotalCount();

            var studentsVM = (studentRepository.GetAll(pageNumber, pageSize)
                    .Select(student => new StudentViewModel
                    {
                        Id = student.Id,
                        Name = student.Name,
                        Email = student.Email,
                        Phone = student.Phone,
                        ImageUrl = student.ImageUrl
                    })).ToList();

            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;

            return View("GetAllStudents", studentsVM);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var student = await studentRepository.GetById(id, isTracked: false);
            
            if (student is null)
            {
                return NotFound($"student with id = {id} wasn't found");
            }

            var studentVM = new StudentViewModel()
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Phone = student.Phone,
                ImageUrl = student.ImageUrl
            };

            return View("GetStudentDetails", studentVM);
        }


        [HttpGet]
        public async Task<IActionResult> AddStudent()
        {
            return View("AddNewStudent");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudent(AddStudentViewModel studentVM)
        {
            if (!ModelState.IsValid)
            {
                return View("AddNewStudent", studentVM);
            }

            await studentRepository.Add(new Student()
            {
                Name = studentVM.Name,
                Email = studentVM.Email,
                Phone = studentVM.Phone,
            });

            return RedirectToAction("GetAllStudents", new { pageNumber = 1, pageSize = 10 });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var student = await studentRepository.GetById(id, isTracked: false);

            if (student is null)
            {
                return NotFound($"student with id = {id} wasn't found");
            }

            var studentVM = new EditStudentViewModel()
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Phone = student.Phone,
                ImageUrl = student.ImageUrl
            };

            return View("EditStudent", studentVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditStudentViewModel studentVM)
        {
            if (id != studentVM.Id)
            {
                return BadRequest("Student ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return View("EditStudent", studentVM);
            }

            //var student = await db.Students.FirstOrDefaultAsync(s => !s.IsDeleted && s.Id == id);
            var student = await studentRepository.GetById(id, isTracked: true);

            if (student is null)
            {
                return NotFound($"Student with id = {id} wasn't found");
            }

            student.Id = studentVM.Id;
            student.Name = studentVM.Name;
            student.Email = studentVM.Email;
            student.Phone = studentVM.Phone;
            student.ImageUrl = studentVM.ImageUrl;
            

            await studentRepository.Edit(student);

            return RedirectToAction("Details", new { id = student.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await studentRepository.GetById(id, true);

            if (student is null)
            {
                return NotFound($"Student with id = {id} wasn't found");
            }

            student.IsDeleted = true;

            await studentRepository.Edit(student);

            return RedirectToAction("GetAllStudents", new { pageNumber = 1, pageSize = 10 });
        }
    }
}