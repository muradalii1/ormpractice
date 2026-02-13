using orm.Data;

AppDbContext appdbcontext = new AppDbContext();
//var students = appdbcontext.Students.ToList();
//foreach (var student in students)
//{
//    Console.WriteLine(student);
//}
var student = appdbcontext.Students.
    Where(s => s.age >21)    
    .ToList();
foreach (var item in student)
{
    Console.WriteLine(item);
}