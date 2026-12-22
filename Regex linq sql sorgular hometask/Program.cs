using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqHomework
{
    class Employee
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public int Age { get; set; }
        public string? City { get; set; }
        public string? Department { get; set; }
        public double Salary { get; set; }
        public int Experience { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Fullname: {FullName}, Age: {Age}, City: {City}, Department: {Department}, Salary: {Salary}, Experience: {Experience}";
        }
    }

    class Program
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, FullName = "Ali Mammadov", Age = 28, City = "Baku", Department = "IT", Salary = 2500, Experience = 5 },
                new Employee { Id = 2, FullName = "Aysel Aliyeva", Age = 25, City = "Ganja", Department = "HR", Salary = 1800, Experience = 3 },
                new Employee { Id = 3, FullName = "Murad Hasanov", Age = 32, City = "Baku", Department = "Finance", Salary = 3200, Experience = 8 },
                new Employee { Id = 4, FullName = "Leyla Karimova", Age = 27, City = "Sumqayit", Department = "IT", Salary = 2800, Experience = 4 },
                new Employee { Id = 5, FullName = "Nigar Abbasova", Age = 30, City = "Baku", Department = "Marketing", Salary = 2100, Experience = 6 },
                new Employee { Id = 6, FullName = "Rashad Aliyev", Age = 35, City = "Ganja", Department = "Finance", Salary = 4000, Experience = 12 },
                new Employee { Id = 7, FullName = "Sabina Huseynova", Age = 24, City = "Baku", Department = "HR", Salary = 1600, Experience = 2 },
                new Employee { Id = 8, FullName = "Elvin Mammadli", Age = 29, City = "Sumqayit", Department = "IT", Salary = 3000, Experience = 7 },
                new Employee { Id = 9, FullName = "Gunel Ismayilova", Age = 31, City = "Ganja", Department = "Marketing", Salary = 2400, Experience = 9 },
                new Employee { Id = 10, FullName = "Orkhan Rahimov", Age = 26, City = "Baku", Department = "Finance", Salary = 2200, Experience = 4 },
                new Employee { Id = 11, FullName = "Fidan Quliyeva", Age = 33, City = "Sumqayit", Department = "HR", Salary = 2700, Experience = 10 },
                new Employee { Id = 12, FullName = "Tural Safarov", Age = 38, City = "Baku", Department = "IT", Salary = 4500, Experience = 15 },
                new Employee { Id = 13, FullName = "Zahra Ahmadova", Age = 23, City = "Ganja", Department = "Marketing", Salary = 1500, Experience = 1 },
                new Employee { Id = 14, FullName = "Kamran Ibrahimov", Age = 40, City = "Baku", Department = "Finance", Salary = 5000, Experience = 18 },
                new Employee { Id = 15, FullName = "Amina Valiyeva", Age = 28, City = "Sumqayit", Department = "IT", Salary = 2600, Experience = 5 },
                new Employee { Id = 16, FullName = "Samir Nabiyev", Age = 34, City = "Ganja", Department = "HR", Salary = 2300, Experience = 11 },
                new Employee { Id = 17, FullName = "Rena Mustafayeva", Age = 29, City = "Baku", Department = "Marketing", Salary = 3100, Experience = 7 },
                new Employee { Id = 18, FullName = "Emin Jafarov", Age = 36, City = "Sumqayit", Department = "Finance", Salary = 3800, Experience = 13 },
                new Employee { Id = 19, FullName = "Leman Rustamova", Age = 22, City = "Ganja", Department = "IT", Salary = 1700, Experience = 1 },
                new Employee { Id = 20, FullName = "Nihad Huseynli", Age = 27, City = "Baku", Department = "HR", Salary = 2000, Experience = 4 }
            };

            //1.Yaşı 30 - dan böyük və maaşı 3000 - dən yüksək olan işçiləri tapın.
            var result1 = from e in employees
                         where e.Age>30 && e.Salary>300
                         select e;
            foreach (var e in result1)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");
            //2.Baku və Ganja şəhərlərində yaşayan işçiləri tapın.
            var result2 = from e in employees
                         where e.City=="Baku"|| e.City=="Ganja"
                         select e;
            foreach (var e in result2)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //3.Yaşı 25–35 arasında olan və IT və ya Finance şöbəsində çalışan işçiləri tapın.
            var result3 = from e in employees
                         where (e.Age>25 && e.Age<35)&&(e.Department=="IT" || e.Department=="FInance")
                         select e;
            foreach (var e in result3)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //4.Maaşı 2500 - dən aşağı olan işçilərin yalnız FullName, Department və Salary məlumatlarını çıxarın.
            var result4 = from e in employees
                          where e.Salary < 2500
                          select new
                          {
                              e.FullName,
                              e.Department,
                              e.Salary
                          };
            foreach (var e in result4)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //5.İşçiləri Salary üzrə azalan, eyni maaş olduqda Experience üzrə artan sıra ilə sıralayın.
            var result5 = from e in employees
                         orderby e.Salary descending,e.Experience ascending
                         select e;
            foreach (var e in result5)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //6.Maaşı 2000 - dən 4000 - ə qədər olan və təcrübəsi 5 ildən çox olan işçiləri tapın.
            var result6 = from e in employees
                         where (e.Salary>2000 && e.Salary<4000)&& e.Experience>5
                         select e;
            foreach (var e in result6)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");
            //7.Ən yüksək maaş alan işçini tapın.
            var result7 = (from e in employees
                         orderby e.Salary descending
                         select e).Take(1);

            Console.WriteLine(result7);
            Console.WriteLine("-----------------------------------------------------------");

            //8.Ən yüksək maaş alan ilk 5 işçini tapın.
            var result8 = (from e in employees
                           orderby e.Salary descending
                           select e).Take(5);
            foreach (var e in result8)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //9.IT şöbəsində çalışan və Baku şəhərində yaşayan işçilərin sayını hesablayın.
            var result9= (from e in employees
                          where e.Department == "IT" && e.City == "Baku"
                           select e).Count();
           
                Console.WriteLine(result9);
            
            Console.WriteLine("-----------------------------------------------------------");

            //10.Təcrübəsi 5 ildən çox və yaşı 30 - dan az olan işçiləri tapın.
            var result10 = from e in employees
                           where e.Experience>5 && e.Age<30
                           select e;
            foreach (var e in result10)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //11.HR və Marketing şöbələrində işləməyən işçiləri tapın.
            var result11 = from e in employees
                            where e.Department != "IT" || e.Department != "Marketing"
                            select e;
            foreach (var e in result11)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //12.Ən az təcrübəsi olan işçini tapın.
            var result12= (from e in employees
                           orderby e.Experience ascending
                           select e).Take(1);
            Console.WriteLine(result12);

            //13.Bütün fərqli şəhərlərin adlarını təkrarsız şəkildə çıxarın.
            var result13 = (from e in employees
                           select e.City).Distinct();
            foreach (var e in result13)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //14.Maaşı 2500 - dən yüksək olan işçilərin adlarını əlifba sırası ilə sıralayın.
            var result14 = from e in employees
                            where e.Salary > 2500 orderby e.FullName ascending
                            select e.FullName;
            foreach (var e in result14)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");

            //15.Yaşı 25 - dən böyük, təcrübəsi 5 ildən çox və Baku şəhərində yaşamayan işçiləri tapın.
            var result15= from e in employees
                          where 
            foreach (var e in result15)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("-----------------------------------------------------------");
        }

    }
}