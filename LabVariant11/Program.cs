using System;
using System.Collections.Generic;
using System.Text;

namespace LabVariant11
{
    // =========================
    // Задача 1: AreaCalculator
    // =========================
    class AreaCalculator
    {
        // Площа кола: πr²
        public double CalculateArea(double radius)
        {
            return Math.PI * radius * radius;
        }

        // Площа прямокутника: a * b
        public double CalculateArea(double width, double height)
        {
            return width * height;
        }

        // Площа трикутника: 0.5 * a * h
        // Третій параметр - маркер, щоб метод був перевантажений
        public double CalculateArea(double triangleBase, double height, bool isTriangle)
        {
            return 0.5 * triangleBase * height;
        }
    }

    // ============================================
    // Задача 2: Поліморфізм у банківських рахунках
    // ============================================
    abstract class BankAccount
    {
        public string Owner { get; set; }
        public decimal Balance { get; protected set; }

        protected BankAccount(string owner, decimal balance)
        {
            Owner = owner;
            Balance = balance;
        }

        // Абстрактний метод – кожен тип рахунку рахує відсотки по-своєму
        public abstract decimal CalculateInterest();

        public void AddInterest()
        {
            Balance += CalculateInterest();
        }
    }

    class SavingsAccount : BankAccount
    {
        public decimal AnnualRate { get; set; }  // наприклад, 5% річних

        public SavingsAccount(string owner, decimal balance, decimal annualRate)
            : base(owner, balance)
        {
            AnnualRate = annualRate;
        }

        public override decimal CalculateInterest()
        {
            // простий приклад – відсоток від балансу
            return Balance * AnnualRate;
        }
    }

    class CheckingAccount : BankAccount
    {
        public decimal MonthlyFee { get; set; }

        public CheckingAccount(string owner, decimal balance, decimal monthlyFee)
            : base(owner, balance)
        {
            MonthlyFee = monthlyFee;
        }

        public override decimal CalculateInterest()
        {
            // Нехай поточний рахунок майже не приносить відсотків,
            // але ми повертаємо клієнту, наприклад, 0.5% від балансу мінус комісію
            decimal interest = Balance * 0.005m;
            return interest - MonthlyFee;
        }
    }

    // ==========================================
    // Задача 3: Інтерфейс IPrintable + класи
    // ==========================================
    interface IPrintable
    {
        void PrintInfo();
    }

    class Book : IPrintable
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Книга: \"{Title}\", автор: {Author}");
        }
    }

    class Magazine : IPrintable
    {
        public string Title { get; set; }
        public int IssueNumber { get; set; }

        public Magazine(string title, int issueNumber)
        {
            Title = title;
            IssueNumber = issueNumber;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Журнал: \"{Title}\", випуск №{IssueNumber}");
        }
    }

    class Newspaper : IPrintable
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }

        public Newspaper(string title, DateTime date)
        {
            Title = title;
            Date = date;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Газета: \"{Title}\", дата: {Date:dd.MM.yyyy}");
        }
    }

    // =====================================
    // Задача 4: Поліморфізм у транспорті
    // =====================================
    abstract class Transport
    {
        public string Name { get; set; }

        protected Transport(string name)
        {
            Name = name;
        }

        public abstract void Move();
    }

    class Car : Transport
    {
        public Car(string name) : base(name) { }

        public override void Move()
        {
            Console.WriteLine($"{Name}: їде по дорозі на 80 км/год.");
        }
    }

    class Bicycle : Transport
    {
        public Bicycle(string name) : base(name) { }

        public override void Move()
        {
            Console.WriteLine($"{Name}: рухається по велодоріжці на 20 км/год.");
        }
    }

    class Train : Transport
    {
        public Train(string name) : base(name) { }

        public override void Move()
        {
            Console.WriteLine($"{Name}: рухається по рейках на 120 км/год.");
        }
    }

    // =====================================
    // Головний клас програми
    // =====================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // -------- Задача 1 ----------------
            Console.WriteLine("Задача 1: Перевантаження методів для обчислення площі");
            var calc = new AreaCalculator();

            double circleArea = calc.CalculateArea(5.0);              // коло радіусом 5
            double rectArea = calc.CalculateArea(4.0, 6.0);           // прямокутник 4x6
            double triArea = calc.CalculateArea(3.0, 8.0, true);      // трикутник (основа 3, висота 8)

            Console.WriteLine($"Площа кола (r=5): {circleArea:F2}");
            Console.WriteLine($"Площа прямокутника (4x6): {rectArea:F2}");
            Console.WriteLine($"Площа трикутника (a=3, h=8): {triArea:F2}");
            Console.WriteLine();

            // -------- Задача 2 ----------------
            Console.WriteLine("Задача 2: Поліморфізм у банківських рахунках");

            BankAccount[] accounts =
            {
                new SavingsAccount("Іван", 10000m, 0.05m),  // 5% річних
                new CheckingAccount("Марія", 5000m, 10m)    // комісія 10 грн
            };

            foreach (var acc in accounts)
            {
                decimal interest = acc.CalculateInterest();
                Console.WriteLine($"{acc.Owner}: відсотки = {interest:F2} грн");
                acc.AddInterest();
                Console.WriteLine($"{acc.Owner}: баланс після нарахування = {acc.Balance:F2} грн");
                Console.WriteLine();
            }

            // -------- Задача 3 ----------------
            Console.WriteLine("Задача 3: Використання інтерфейсу IPrintable");

            IPrintable[] printableItems =
            {
                new Book("Мистецтво війни", "Сунь-Цзи"),
                new Magazine("Наука і життя", 5),
                new Newspaper("Щоденні новини", DateTime.Today)
            };

            foreach (var item in printableItems)
            {
                item.PrintInfo();
            }
            Console.WriteLine();

            // -------- Задача 4 ----------------
            Console.WriteLine("Задача 4: Поліморфізм у транспорті");

            List<Transport> transports = new List<Transport>
            {
                new Car("Автомобіль"),
                new Bicycle("Велосипед"),
                new Train("Потяг")
            };

            foreach (var t in transports)
            {
                t.Move();
            }

            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}
