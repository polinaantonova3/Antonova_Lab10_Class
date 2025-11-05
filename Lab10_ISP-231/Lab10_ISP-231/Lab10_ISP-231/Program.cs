//using System.Collections.Generic;
//namespace Lab10_ISP_231
//{
//    internal class Program
//    {
//        delegate int MathOperation(int a, int b);
//        static void Main(string[] args)
//        {
            //MathOperation add = (a, b) => a + b;
            //Console.WriteLine(add(2, 3));

            //Func<int, int, int> sum = (a, b) => a + b;
            //Console.WriteLine(sum(3, 7));

            //Func<int, string> numberToWord = num =>
            //{
            //    switch (num)
            //    {
            //        case 1: return "один";
            //        case 2: return "два";
            //        default: return "много";
            //    }
            //};
            //Console.WriteLine(numberToWord(2));

            //List<Student> students = new()
            //{
            //    new Student { Name = "Андрей", Score = 90 },
            //    new Student { Name = "Вика", Score = 78 },
            //    new Student { Name = "Денис", Score = 84 },
            //    new Student { Name = "Лена", Score = 95 },
            //    new Student { Name = "Олег", Score = 65 },
            //};
            //var goodStudents = students
            //    .Where(s => s.Score > 80)
            //    .OrderBy(s => s.Name);
            //var averageScore = students.Average(s => s.Score);
            //Console.WriteLine("Студенты с баллом > 80:");
            //foreach (var s in goodStudents)
            //    Console.WriteLine($"{s.Name} - {s.Score}");
            //Console.WriteLine($"Средний балл: {averageScore:F1}");

            //List<Student> goodStudents = new List<Student>();
            //int total = 0;
            //foreach (var s in students)
            //{
            //    total += s.Score;
            //    if (s.Score > 80)
            //        goodStudents.Add(s);
            //}
            //goodStudents.Sort((a, b) => a.Name.CompareTo(b.Name));
            //Console.WriteLine("Студенты с баллом выше 80: ");
            //foreach (var s in goodStudents)
            //{
            //    Console.WriteLine($"{s.Name} - {s.Name}");
            //}
            //Console.WriteLine($"Средний балл: {(double)total / students.Count:F1}");
            
            //foreach (int number in GenerateNumbers())
            //{
            //    Console.WriteLine($"Получено число: {number}");
            //}

            //Animal[] animals =
            //{
            //    new Dog {Name = "Бобик"},
            //    new Cat {Name = "Мурка"}
            //};
            //foreach (var animal in animals)
            //{
            //    animal.Info();
            //    animal.MakeSound();
            //}

            //Duck duck = new Duck();
            //((IFlier)duck).Fly();
            //((ISwimmer)duck).Swim();

            //Book book = new Book { Name = "Война и мир" };
            //Console.WriteLine(book.Name);

            //List<ISound> sounds = new List<ISound>
            //{
            //    new Bird(),
            //    new Phone()
            //};
            //foreach(var sound in sounds)
            //{
            //    sound.MakeSound();
            //}

            //Button button = new Button();
            //button.OnClick += () => Console.WriteLine("Кнопка нажата!");
            //button.Click();

            //int Square(int x)
            //{
            //    return x * x;
            //}
            //Console.WriteLine(Square(5));
            //Func<int, int> square = x => x * x;
            //Console.WriteLine(square(5));

            //Dog dog = new Dog { Name = "Бобик" };
            //Cat cat = new Cat { Name = "Мурка" };
            //dog.Info();
            //dog.MakeSound();
            //cat.Info();
            //cat.MakeSound();

            //Student student1 = new Student();
            //student1.Name = "Денис";
            //student1.University = "ВФ ВолГУ";
            //student1.SayHello();

            //Person student2 = new Person();
            //student2.Name = "";
            //student2.SayHello();
            //Console.WriteLine($"Учится в: {student1.University}");

        //    var monster = new
        //    {
        //        Name = "Дракон",
        //        Level = 500,
        //        HP = 30_000,
        //        Damage = 15_000,
        //        isBoss = true

        //    };  
        //Console.WriteLine(monster.Name);
        //    var products = new[]
        //    {
        //    new{ Name = "Молоко", Price = 100, Category = "Продукты"},
        //    new{Name = "Ноутбук", Price = 100_000, Category = "Электроника"},
        //    };
        //    foreach(var product in products)
        //    {
        //        Console.WriteLine($"{product.Name}({product.Category}) - {product.Price}");
        //    }
        //}

        //class Person
        //{
        //    public string? Name { get; set; }
        //    public virtual void SayHello()
        //    {
        //        Console.WriteLine($"Привет, меня зовут {Name}!");
        //    }
        //}
        //class Student: Person
        //{
        //    public string? University { get; set; }
        //    public override void SayHello()
        //    {
        //        base.SayHello();
        //        Console.WriteLine($"Привет! Я {Name}, учусь в{University}.");
        //    }
        //}

        //public class Button
        //{
        //    public event Action OnClick;
        //    public void Click()
        //    {
        //        OnClick?.Invoke();
        //    }
        //}


        //static async Task BoilWaterAsyns()
        //{
        //    Console.WriteLine("2. Кипятим воду(ждем 3 секунды)...");
        //    await Task.Delay(3000);
        //    Console.WriteLine("...вода закипела!");
        //}

        //static async Task SliceLemonAsync()
        //{
        //    Console.WriteLine("3. Режем лимон(ждем 2 секунды)...");
        //    await Task.Delay(2000);
        //    Console.WriteLine("...лимон порезан!");
        //}

        //static async Task Main()
        //{
        //    Console.WriteLine("1. Включили чайник...");
        //    Task boilTask = BoilWaterAsyns();
        //    Task scileTask = SliceLemonAsync();
        //    await Task.WhenAll(boilTask, scileTask);
        //    Console.WriteLine("4. Завариваем чай с лимоном!");
        //}

        //static IEnumerable<int> GenerateNumbers()
        //{
        //    Console.WriteLine("Начинаем генерацию...");
        //    yield return 1;
        //    Console.WriteLine("Пауза...");
        //    yield return 2;
        //    Console.WriteLine("И еще раз...");
        //    yield return 3;
        //    Console.WriteLine("Готово!");
        //}
//    }
    
//}
