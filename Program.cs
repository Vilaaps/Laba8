
//using Laba8.Base;
//namespace Laba8
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Percon2 percon = new Percon2();
//            percon.name = "Olesya";

//            Product appl = new Product() { Name = "Apple", Price = 30m, _quantity = 1 };
//            Product banana = new Product() { Name = "Banana", Price = 50m, _quantity = -1 };

//            Hero hero = new("df", 370);
//            hero.TakeDamage(50);
//            hero.Heal(10);

//            Percon3 ivan = new();
//            ivan.name = "Ivan";
//            Percon3 pavel = ivan;
//            pavel.name = "Pavel";
//            Console.WriteLine(ivan.name);
//            Console.WriteLine(pavel.name);

//            Base.Person tom = new Person("Tom");
//            tom.Print();

//            Company microsoft = new Company("");
//        }
//    }

//    class Percon2
//    {
//        public string name;
//    }
//    struct Percon3
//    {
//        public string name;
//    }

//    namespace Base
//    {
//        class Company
//        {
//            string tittle;
//            public Company(string tittle) => this.tittle = tittle;
//            public void Print() => Console.WriteLine($"Компания: {tittle}");
//        }

//        class Person
//        {

//            string name;
//            Company company;
//            public Person(string name, Company company)
//            {
//                this.name = name;
//                this.company = company;
//            }
//            public void Print()

//            {

//                Console.WriteLine($"Имя: {name}");

//                company.Print();

//            }
//            public Person(string name) => this.name = name;
//            public void Print() => Console.WriteLine($"Имя: {name}");

//        }
//    }
//}
