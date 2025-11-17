using System;



namespace Laba8_Meshcheryakov
{
    public class System
    {
        public static void Print() => Console.WriteLine("MyNamespace.System.Print()");
    }
}

// Задание1
public class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int God { get; set; }
    public int Probeg { get; set; }

    //Задание 2
    public void PrintInfo()
    {
        Console.WriteLine($"Марка: {Brand}, Модель: {Model}, Год: {God}, Пробег: {Probeg}");
    }
}

//Задание 3
public class ValueChecker
{
    public void CheckType(object input)
    {
        if (input.GetType().IsValueType)
        {
            Console.WriteLine($"'{input}' value type");
        }
        else
        {
            Console.WriteLine($"'{input}' reference type");
        }
    }
}

//Задание 5:
public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}


public struct Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }
    public Point Position { get; set; }

    public Rectangle(int width, int height, Point position)
    {
        Width = width;
        Height = height;
        Position = position;
    }

    public int CalculateArea() => Width * Height;

    public int CalculatePerimeter() => 2 * (Width + Height);

    public bool ContainsPoint(Point p)
    {
        return p.X >= Position.X && p.X <= Position.X + Width &&
               p.Y >= Position.Y && p.Y <= Position.Y + Height;
    }
}

class Program
{
    static void Main(string[] args)
    {
        //Задание 1
        Console.WriteLine("=== Задание 1: Класс Car ===");
        var car1 = new Car { Brand = "Toyota", Model = "Corolla", God = 2020, Probeg = 45000 };
        var car2 = new Car { Brand = "Audi", Model = "A8", God = 2022, Probeg = 12000 };

        car1.PrintInfo();
        car2.PrintInfo();

        Console.WriteLine();

        //Задание 2
        
        var user = new
        {
            Name = "Иван Петров",
            Email = "ivan@mail.ru",
            IsActive = true
        };

        Console.WriteLine($"Имя: {user.Name}, Email: {user.Email}, Активен: {user.IsActive}");
        Console.WriteLine();

        //Задание 3 
        

        var checker = new ValueChecker();
        checker.CheckType(42);
        checker.CheckType("Hello");
        checker.CheckType(new object());
        checker.CheckType(3.14);
        Console.WriteLine();

       
       //Задание 4
        

       
        global::System.Console.WriteLine();
        Laba8_Meshcheryakov.System.Print();
        Console.WriteLine();

        
        //Задание 5


        var rect = new Rectangle(10, 5, new Point(0, 0));

        Console.WriteLine($"Площадь: {rect.CalculateArea()}");
        Console.WriteLine($"Периметр: {rect.CalculatePerimeter()}");

        var points = new[] { new Point(2, 2), new Point(15, 3), new Point(-1, 1) };

        foreach (var point in points)
        {
            bool inside = rect.ContainsPoint(point);
            Console.WriteLine($"{point.X}, {point.Y} {inside}");
        }
    }
}