StudentService service = new();

// add new student----------------------------------------------------
// service.AddStudent(new()
// {
//    FullName = "Muhammadsoleh",
//    Email = "muhammadsoleh@test.test",
//    Phone = "+992999999999",
// });



// delete student----------------------------------------------------
// service.Delete(17);

// get student by id----------------------------------------------------
// var student = service.GetStudent(18);
// System.Console.WriteLine(student.FullName);


// get all students----------------------------------------------------
// var students = service.GetStudents();
// foreach(var s in students)
// {
//     System.Console.WriteLine(s.FullName);
// }



// update student ----------------------------------------------------
service.Update(new()
{
    StudentId=18,
    FullName = "Abdullo",
    Email = "abdullo@test.test",
    Phone = "+992999999999",
});


System.Console.WriteLine("Finish!");