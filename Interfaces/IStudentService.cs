public interface IStudentService
{
    void AddStudent(Student student);
    List<Student> GetStudents();
    Student GetStudent(int studentId);
    void Update(Student student);
    void Delete(int studentId);
}