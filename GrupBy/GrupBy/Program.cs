using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqGroupByExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. მარტივი GroupBy მაგალითი
            Console.WriteLine("1. მარტივი GroupBy მაგალითი:");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var groupedNumbers = numbers.GroupBy(n => n % 2);
            
            foreach (var group in groupedNumbers)
            {
                Console.WriteLine(group.Key == 0 ? "ლუწი რიცხვები:" : "კენტი რიცხვები:");
                foreach (var number in group)
                {
                    Console.Write(number + " ");
                }
                Console.WriteLine("\n");
            }

            // 2. GroupBy ობიექტების სიაზე
            Console.WriteLine("2. GroupBy სტუდენტების სიაზე:");
            
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "ანა", Age = 20, Faculty = "ინფორმატიკა" },
                new Student { Id = 2, Name = "ბექა", Age = 22, Faculty = "მათემატიკა" },
                new Student { Id = 3, Name = "გიორგი", Age = 21, Faculty = "ინფორმატიკა" },
                new Student { Id = 4, Name = "დავით", Age = 19, Faculty = "ფიზიკა" },
                new Student { Id = 5, Name = "ეკა", Age = 20, Faculty = "მათემატიკა" },
                new Student { Id = 6, Name = "ვაჟა", Age = 22, Faculty = "ინფორმატიკა" }
            };
            
            
            var res =students.GroupBy(k=>k.Faculty).
                Select(n=>new
            {
                n = n.Key,
                 Count = n.Count(),
                 stu=n.Where(x=>x.Age<21).Select(s=>new
                 {
                     Name=s.Name,
                     Age=s.Age,
                     Faculty=s.Faculty,
                 }).ToList(),
                Items=n.ToList(),
                
                AverageAge = n.Average(s => s.Age)
                
            });
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            

            // დაჯგუფება ფაკულტეტის მიხედვით
            var studentsByFaculty = students.GroupBy(s => s.Faculty);
            
            foreach (var facultyGroup in studentsByFaculty)
            {
                Console.WriteLine($"ფაკულტეტი: {facultyGroup.Key}");
                foreach (var student in facultyGroup)
                {
                    Console.WriteLine($"  - {student.Name} ({student.Age} წლის)");
                }
                Console.WriteLine();
            }

            // 3. GroupBy მრავალი ველის მიხედვით
            Console.WriteLine("3. GroupBy ასაკისა და ფაკულტეტის მიხედვით:");
            
            var studentsByAgeAndFaculty = students
                .GroupBy(s => new { s.Age, s.Faculty });
                
            foreach (var group in studentsByAgeAndFaculty)
            {
                Console.WriteLine($"ასაკი: {group.Key.Age}, ფაკულტეტი: {group.Key.Faculty}");
                foreach (var student in group)
                {
                    Console.WriteLine($"  - {student.Name}");
                }
                Console.WriteLine();
            }

            // 4. GroupBy დამატებითი აგრეგაციებით
            Console.WriteLine("4. GroupBy აგრეგაციებით:");
            
            var facultyStats = students
                .GroupBy(s => s.Faculty)
                .Select(g => new
                {
                    Faculty = g.Key,
                    StudentCount = g.Count(),
                    AverageAge = g.Average(s => s.Age),
                    Youngest = g.Min(s => s.Age),
                    Oldest = g.Max(s => s.Age)
                });
                
            foreach (var stat in facultyStats)
            {
                Console.WriteLine($"ფაკულტეტი: {stat.Faculty}");
                Console.WriteLine($"  სტუდენტების რაოდენობა: {stat.StudentCount}");
                Console.WriteLine($"  საშუალო ასაკი: {stat.AverageAge:F1}");
                Console.WriteLine($"  ყველაზე ახალგაზრდა: {stat.Youngest}");
                Console.WriteLine($"  ყველაზე ხნიერი: {stat.Oldest}");
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Faculty { get; set; }
    }
}