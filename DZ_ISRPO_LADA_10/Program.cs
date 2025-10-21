namespace DZ_ISRPO_LADA_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            //            var student = new
            //            {
            //                Name = "Nadi",
            //                Age = 18,
            //                Group = "ISP-233"
            //            };
            //            Console.WriteLine($"Имя: {student.Name}");
            //            Console.WriteLine($"Возраст: {student.Age}");
            //            Console.WriteLine($"Группа: {student.Group}");
            //            Console.WriteLine();

            //            var students = new[]
            //{
            //                new { Name = "A", Age = 1, Group = "ISP-231" },
            //                new { Name = "B", Age = 2, Group = "ISP-232" },
            //                new { Name = "C", Age = 3, Group = "ISP-233" },
            //                new { Name = "D", Age = 4, Group = "ISP-234" },
            //                new { Name = "E", Age = 5, Group = "ISP-235" },
            //            };
            //            foreach (var s in students)
            //            {
            //                Console.WriteLine($"| {s.Name} | {s.Age} | {s.Group} |");
            //            }

            //Задание 2
            //    List<int> digits = new List<int>();
            //    for (int i = 0; i < 20; i++)
            //    {
            //        digits.Add(i + 1);
            //    }
            //    List<int> evenDigits = digits.FindAll(c => c % 2 == 0);

            //    List<int> multipleThreeDigits = digits.FindAll(c => c % 3 == 0);

            //    Console.WriteLine("Чётные числа: " + string.Join(", ", evenDigits));
            //    Console.WriteLine();
            //    Console.WriteLine("Числа, кратные 3: " + string.Join(", ", multipleThreeDigits));

            //Задание 3
            //List<IPrintable> printables = new List<IPrintable>
            //{
            //    new Book(),
            //    new Magazine(),
            //    new Book(),
            //    new Magazine(),
            //};

            //foreach (var printable in printables)
            //{
            //    printable.PrintInfo();
            //}

            //Задание 4
            //var cities = new List<string> { "Москва", "Санкт-Петербург", "Новосибирск", "Екатеринбург", "Казань", "Киров", "Челябинск", "Самара", "Омск", "Ростов-на-Дону" };

            //var startsWithK = cities.Where(city => city.StartsWith("К"));
            //Console.WriteLine("Города на 'К': " + string.Join(", ", startsWithK));

            //var sortCitiesLength = cities.OrderBy(city => city.Length);
            //Console.WriteLine("sort Length: " + string.Join(", ", sortCitiesLength));

            //var citiesMoreLength = cities.Where(city => city.Length > 6);
            //Console.WriteLine("more 6: " + string.Join(", ", citiesMoreLength));

            //Задание 5
            //static async Task Main(string[] args)
            //{
            //    Console.WriteLine("Ждём данные... Осталось 2 секунды.");

            //    int result = await GetDataAsync();

            //    Console.WriteLine("Данные получены!");
            //    Console.WriteLine($"Результат: {result}");
            //}
            //static async Task<int> GetDataAsync()
            //{
            //    await Task.Delay(2000);
            //    return 0;
            //}

            //Задание 6
            //static async Task Main(string[] args)
            //{
            //    Console.WriteLine("Загрузка данных..");
            //    var students = await LoadStudentsAsync();

            //    var teachers = new List<Teacher>
            //{
            //    new Teacher{name = "AAA", department = "A1"},
            //    new Teacher{name = "BBB", department = "B1"},
            //    new Teacher{name = "CCC", department = "C1"},
            //    new Teacher{name = "CCC", department = "D1"},


            //};

            //    List<IPerson> peopls = new List<IPerson>();
            //    peopls.AddRange(students);
            //    peopls.AddRange(teachers);

            //    var studentsAgeMore = students.Where(c => c.age > 20).ToList();
            //    Console.WriteLine("Студенты старше 20 лет:");
            //    foreach (var student in studentsAgeMore)
            //    {
            //        student.GetDescription();
            //    }
            //    Console.WriteLine();

            //    string department = "A1";
            //    var teacherOfDepartment = teachers
            //        .Where(c => c.department.Equals(department, StringComparison.OrdinalIgnoreCase)).ToList();


            //    Console.WriteLine($"Преподаватели кафедры '{department}':");
            //    foreach (var teacher in teacherOfDepartment)
            //    {
            //        teacher.GetDescription();
            //    }

            //    Console.WriteLine("Сортировка по имени:");

            //    var sortNamePeopls = peopls.OrderBy(c => c.name).ToList();
            //    foreach (var people in sortNamePeopls)
            //    {
            //        people.GetDescription();
            //    }

            //}

            //static async Task<List<Student>> LoadStudentsAsync()
            //{
            //    Console.WriteLine("Загрузка данных студентов...");
            //    await Task.Delay(5000);

            //    return new List<Student>
            //{
            //    new Student { name = "A", age = 10 },
            //    new Student { name = "B", age = 19 },
            //    new Student { name = "C", age = 20 },
            //    new Student { name = "D", age = 21 },
            //};
            //}

        }
    }
}
