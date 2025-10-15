namespace OOP_Ass2
{
    using System;


    struct Person1
    {
        public string Name;
        public int Age;
    }

    class Question1
    {
        public static void Run()
        {
            Person1[] people = new Person1[3];
            people[0] = new Person1 { Name = "Ali", Age = 22 };
            people[1] = new Person1 { Name = "Sara", Age = 19 };
            people[2] = new Person1 { Name = "Omar", Age = 25 };

            Console.WriteLine("---- Question 1 ----");
            foreach (var p in people)
                Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
            Console.WriteLine();
        }
    }

    struct Point
    {
        public double X;
        public double Y;
    }

    class Question2
    {
        public static void Run()
        {
            Point p1, p2;
            Console.WriteLine("---- Question 2 ----");
            Console.Write("Enter X1: ");
            p1.X = double.Parse(Console.ReadLine());
            Console.Write("Enter Y1: ");
            p1.Y = double.Parse(Console.ReadLine());
            Console.Write("Enter X2: ");
            p2.X = double.Parse(Console.ReadLine());
            Console.Write("Enter Y2: ");
            p2.Y = double.Parse(Console.ReadLine());

            double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            Console.WriteLine($"Distance = {distance}");
            Console.WriteLine();
        }
    }

    struct Person2
    {
        public string Name;
        public int Age;
    }

    class Question3
    {
        public static void Run()
        {
            Person2[] persons = new Person2[3];
            Console.WriteLine("---- Question 3 ----");
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Enter name of person {i + 1}: ");
                persons[i].Name = Console.ReadLine();
                Console.Write($"Enter age of person {i + 1}: ");
                persons[i].Age = int.Parse(Console.ReadLine());
            }

            Person2 oldest = persons[0];
            for (int i = 1; i < 3; i++)
                if (persons[i].Age > oldest.Age)
                    oldest = persons[i];

            Console.WriteLine($"Oldest person: {oldest.Name}, Age: {oldest.Age}");
            Console.WriteLine();
        }
    }

    struct Rectangle
    {
        private double width;
        private double height;

        public double Width
        {
            get { return width; }
            set
            {
                if (value >= 0) width = value;
                else Console.WriteLine("Error: Width cannot be negative.");
            }
        }

        public double Height
        {
            get { return height; }
            set
            {
                if (value >= 0) height = value;
                else Console.WriteLine("Error: Height cannot be negative.");
            }
        }

        public double Area => width * height;

        public void DisplayInfo()
        {
            Console.WriteLine($"Width: {width}, Height: {height}, Area: {Area}");
        }
    }

    class Question4
    {
        public static void Run()
        {
            Console.WriteLine("---- Question 4 ----");
            Rectangle rect = new Rectangle();
            rect.Width = 5;
            rect.Height = 10;
            rect.DisplayInfo();
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            Question1.Run();
            Question2.Run();
            Question3.Run();
            Question4.Run();
        }
    }

}
