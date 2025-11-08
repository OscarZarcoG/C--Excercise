namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> number = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var evenNumbers = from num in number
                              where num % 2 == 0
                              select num;

            Console.WriteLine("Even Numbers (Query Sintax):");
            foreach(int num in evenNumbers)
            {
                Console.WriteLine(num);
            }

            var evenNumbersMethod = number.Where(n => n % 2 == 0);
            Console.WriteLine("Even Numbers (Method Sintax):");
            foreach (int num in evenNumbersMethod)
            {
                Console.WriteLine(num);
            }


            List<Student> students = new List<Student>()
            {
                new Student(21, "John"),
                new Student(22, "Jane"),
                new Student(23, "Jake"),
                new Student(24, "Jill"),
                new Student(25, "James")
            };

            var orderedStudents = students.OrderBy(s => s.Name).ThenBy(s => s.Age).ToList();
            var orderedStudentsDesc = students.OrderByDescending(s => s.Name).ThenByDescending(s => s.Age).ToList();
            var groupedStudents = students.GroupBy(s => s.Age).ToList();

            Console.WriteLine("\n\n\nStudents grouped bt age:\n");
            foreach (var group in groupedStudents)
            {
                Console.WriteLine($"Age Group: {group.Key}");
                foreach (var student in group)
                {
                    Console.WriteLine($" - {student.Name}, Age: {student.Age}");
                }
            }
        }
    }

    public class Student
    {
        public int Age { get; set; }
        public string Name { get; set; }

        public Student() { }

        public Student(int age, string name)
        {
            Age = age;
            Name = name;
        }
    }
}
