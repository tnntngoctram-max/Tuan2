using System;
using System.Collections.Generic;
using System.Linq;  
namespace Tuan2
{
    class Student 
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
         
    }
    class Program
    {
        static void Main(string[] args)
        {
            List<Student> Student = new List<Student>()
            {
            new Student { Id = 1, Name = "An", Age = 15 },
            new Student { Id = 2, Name = "Binh", Age = 17 },
            new Student { Id = 3, Name = "Anh", Age = 14 },
            new Student { Id = 4, Name = "Dung", Age = 20 },
            new Student { Id = 5, Name = "Hoang", Age = 19 },
            };

            //a. In danh sách toàn bộ học sinh
            Console.WriteLine("a. Danh sach toan bo hoc sinh:");
            foreach (var student in Student)
            {
                Console.WriteLine($"\t{student.Id} - {student.Name} - {student.Age}");
            }

            //b. Tìm và in danh sách các học sinh có tuổi từ 15 đến 18
            Console.WriteLine("b. Danh sach hoc sinh có tuoi tu 15 đen 18:");
            var hs15den18 = Student.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var student in hs15den18)
            {
                Console.WriteLine($"\t{student.Id} - {student.Name} - {student.Age}");
            }

            //c. Tìm và in danh sách các học sinh có tên bắt đầu bằng chữ 'A'
            Console.WriteLine("c. Danh sach hoc sinh có ten bat đau bang chu 'A':");
            var hsTenA = Student.Where(s => s.Name.StartsWith("A"));
            foreach (var student in hsTenA)
            {
                Console.WriteLine($"\t{student.Id} - {student.Name} - {student.Age}");
            }

            //d. Tính tổng tuổi của tất cả học sinh trong danh sách
            int hs = Student.Sum(s => s.Age);
            Console.WriteLine($"d. Tong tuoi cua tat ca hoc sinh: {hs}");

            //e. Tìm và in học sinh có tuổi lớn nhất
            int maxAge = Student.Max(s => s.Age);
            var hsMaxAge = Student.Where(s => s.Age == maxAge);
            Console.WriteLine("e. Hoc sinh có tuoi lon nhat: ");
            foreach (var student in hsMaxAge)
            {
                Console.WriteLine($"\t{student.Id} - {student.Name} - {student.Age}");
            }

            //f. Sắp xếp danh sách học theo tuổi tăng dần và in ra danh sách đã sắp xếp
            var sortedStudents = Student.OrderBy(s => s.Age);
            Console.WriteLine("f. Danh sach hoc sinh sap xep theo tuoi tang dan:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine($"\t{student.Id} - {student.Name} - {student.Age}");
            }
        }
    }
}
