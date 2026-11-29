using StudentManagement.Models;
namespace StudentManagement.Interfaces;

public interface IStudentService 
{
    Task<IEnumerable<Student>> GetAllStudentsAsync();
    Task<Student> GetStudenByIdAsync(int id);
    Task<Student> CreateStudentAsync(Student student);
    Task<bool> UpdateStudentAsync(int id, Student student);
    Task<bool> DeleteStudentAsync(int id);

}

