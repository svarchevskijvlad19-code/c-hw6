// Завдання 1


//using System;

//class Journal
//{
//    public string Name { get; set; }
//    public int Employees { get; set; }

//    public Journal(string name, int employees)
//    {
//        Name = name;
//        Employees = employees;
//    }

//    public static Journal operator +(Journal j, int value)
//    {
//        j.Employees += value;
//        return j;
//    }

//    public static Journal operator -(Journal j, int value)
//    {
//        j.Employees -= value;
//        return j;
//    }

//    public static bool operator ==(Journal a, Journal b)
//    {
//        return a.Employees == b.Employees;
//    }

//    public static bool operator !=(Journal a, Journal b)
//    {
//        return a.Employees != b.Employees;
//    }

//    public static bool operator <(Journal a, Journal b)
//    {
//        return a.Employees < b.Employees;
//    }

//    public static bool operator >(Journal a, Journal b)
//    {
//        return a.Employees > b.Employees;
//    }

//    public override bool Equals(object obj)
//    {
//        if (obj is Journal)
//            return Employees == ((Journal)obj).Employees;

//        return false;
//    }

//    public override int GetHashCode()
//    {
//        return Employees.GetHashCode();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Journal j1 = new Journal("Новини", 10);
//        Journal j2 = new Journal("Спорт", 15);

//        j1 = j1 + 5;
//        j2 = j2 - 3;

//        Console.WriteLine(j1.Employees);
//        Console.WriteLine(j2.Employees);

//        Console.WriteLine(j1 == j2);
//        Console.WriteLine(j1 > j2);
//        Console.WriteLine(j1.Equals(j2));
//    }
//}


// Завдання 2


//using System;

//class Shop
//{
//    public string Name { get; set; }
//    public double Area { get; set; }

//    public Shop(string name, double area)
//    {
//        Name = name;
//        Area = area;
//    }

//    public static Shop operator +(Shop s, double value)
//    {
//        s.Area += value;
//        return s;
//    }

//    public static Shop operator -(Shop s, double value)
//    {
//        s.Area -= value;
//        return s;
//    }

//    public static bool operator ==(Shop a, Shop b)
//    {
//        return a.Area == b.Area;
//    }

//    public static bool operator !=(Shop a, Shop b)
//    {
//        return a.Area != b.Area;
//    }

//    public static bool operator <(Shop a, Shop b)
//    {
//        return a.Area < b.Area;
//    }

//    public static bool operator >(Shop a, Shop b)
//    {
//        return a.Area > b.Area;
//    }

//    public override bool Equals(object obj)
//    {
//        if (obj is Shop)
//            return Area == ((Shop)obj).Area;

//        return false;
//    }

//    public override int GetHashCode()
//    {
//        return Area.GetHashCode();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Shop s1 = new Shop("АТБ", 100);
//        Shop s2 = new Shop("Сільпо", 150);

//        s1 = s1 + 20;
//        s2 = s2 - 30;

//        Console.WriteLine(s1.Area);
//        Console.WriteLine(s2.Area);

//        Console.WriteLine(s1 == s2);
//        Console.WriteLine(s1 > s2);
//        Console.WriteLine(s1.Equals(s2));
//    }
//}


// Завдання 3


//using System;
//using System.Collections.Generic;

//class BookList
//{
//    public List<string> Books { get; set; }

//    public BookList()
//    {
//        Books = new List<string>();
//    }

//    public void Add(string book)
//    {
//        Books.Add(book);
//    }

//    public void Remove(string book)
//    {
//        Books.Remove(book);
//    }

//    public bool Contains(string book)
//    {
//        return Books.Contains(book);
//    }

//    public string this[int index]
//    {
//        get { return Books[index]; }
//        set { Books[index] = value; }
//    }

//    public static BookList operator +(BookList list, string book)
//    {
//        list.Add(book);
//        return list;
//    }

//    public static BookList operator -(BookList list, string book)
//    {
//        list.Remove(book);
//        return list;
//    }

//    public void Show()
//    {
//        foreach (string book in Books)
//        {
//            Console.WriteLine(book);
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        BookList list = new BookList();

//        list = list + "Гаррі Поттер";
//        list = list + "Маленький принц";
//        list = list + "Шерлок Холмс";

//        Console.WriteLine("Список книг:");
//        list.Show();

//        Console.WriteLine("Є книга? " + list.Contains("Гаррі Поттер"));

//        list = list - "Маленький принц";

//        Console.WriteLine("Після видалення:");
//        list.Show();

//        Console.WriteLine("Перша книга: " + list[0]);
//    }
//}


// Завдання 4


//using System;

//class TemperatureArray
//{
//    public double Monday { get; set; }
//    public double Tuesday { get; set; }
//    public double Wednesday { get; set; }
//    public double Thursday { get; set; }
//    public double Friday { get; set; }
//    public double Saturday { get; set; }
//    public double Sunday { get; set; }

//    public double this[int index]
//    {
//        get
//        {
//            switch (index)
//            {
//                case 0: return Monday;
//                case 1: return Tuesday;
//                case 2: return Wednesday;
//                case 3: return Thursday;
//                case 4: return Friday;
//                case 5: return Saturday;
//                case 6: return Sunday;
//                default: throw new IndexOutOfRangeException();
//            }
//        }

//        set
//        {
//            switch (index)
//            {
//                case 0: Monday = value; break;
//                case 1: Tuesday = value; break;
//                case 2: Wednesday = value; break;
//                case 3: Thursday = value; break;
//                case 4: Friday = value; break;
//                case 5: Saturday = value; break;
//                case 6: Sunday = value; break;
//                default: throw new IndexOutOfRangeException();
//            }
//        }
//    }

//    public double Average()
//    {
//        double sum = 0;

//        for (int i = 0; i < 7; i++)
//        {
//            sum += this[i];
//        }

//        return sum / 7;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        TemperatureArray temp = new TemperatureArray();

//        for (int i = 0; i < 7; i++)
//        {
//            Console.Write("Введіть температуру: ");
//            temp[i] = Convert.ToDouble(Console.ReadLine());
//        }

//        Console.WriteLine("Середня температура: " + temp.Average());
//    }
//}


// Завдання 5


//using System;

//class Fraction
//{
//    private int numerator;
//    private int denominator;

//    public int Numerator
//    {
//        get { return numerator; }
//        set { numerator = value; }
//    }

//    public int Denominator
//    {
//        get { return denominator; }
//        set
//        {
//            if (value == 0)
//                throw new ArgumentException("Знаменник не може бути нулем");

//            denominator = value;
//        }
//    }

//    public Fraction(int n, int d)
//    {
//        Numerator = n;
//        Denominator = d;
//        Reduce();
//    }

//    public void Reduce()
//    {
//        int a = Math.Abs(numerator);
//        int b = Math.Abs(denominator);

//        while (b != 0)
//        {
//            int temp = b;
//            b = a % b;
//            a = temp;
//        }

//        numerator /= a;
//        denominator /= a;

//        if (denominator < 0)
//        {
//            numerator = -numerator;
//            denominator = -denominator;
//        }
//    }

//    public static Fraction operator +(Fraction a, Fraction b)
//    {
//        return new Fraction(
//            a.Numerator * b.Denominator + b.Numerator * a.Denominator,
//            a.Denominator * b.Denominator);
//    }

//    public static Fraction operator -(Fraction a, Fraction b)
//    {
//        return new Fraction(
//            a.Numerator * b.Denominator - b.Numerator * a.Denominator,
//            a.Denominator * b.Denominator);
//    }

//    public static Fraction operator *(Fraction a, Fraction b)
//    {
//        return new Fraction(
//            a.Numerator * b.Numerator,
//            a.Denominator * b.Denominator);
//    }

//    public static Fraction operator /(Fraction a, Fraction b)
//    {
//        return new Fraction(
//            a.Numerator * b.Denominator,
//            a.Denominator * b.Numerator);
//    }

//    public static bool operator ==(Fraction a, Fraction b)
//    {
//        return a.Numerator * b.Denominator ==
//               b.Numerator * a.Denominator;
//    }

//    public static bool operator !=(Fraction a, Fraction b)
//    {
//        return !(a == b);
//    }

//    public override bool Equals(object obj)
//    {
//        if (obj is Fraction)
//            return this == (Fraction)obj;

//        return false;
//    }

//    public override int GetHashCode()
//    {
//        return (Numerator, Denominator).GetHashCode();
//    }

//    public override string ToString()
//    {
//        return Numerator + "/" + Denominator;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Fraction a = new Fraction(1, 2);
//        Fraction b = new Fraction(1, 3);

//        Console.WriteLine("Додавання: " + (a + b));
//        Console.WriteLine("Віднімання: " + (a - b));
//        Console.WriteLine("Множення: " + (a * b));
//        Console.WriteLine("Ділення: " + (a / b));

//        Console.WriteLine("Рівні: " + (a == b));
//    }
//}


// Завдання 6


using System;

class Product
{
    public string Name { get; set; }

    private int quantity;
    private double price;

    public int Quantity
    {
        get { return quantity; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Кількість не може бути від'ємною");

            quantity = value;
        }
    }

    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ціна не може бути від'ємною");

            price = value;
        }
    }

    public Product(string name, int quantity, double price)
    {
        Name = name;
        Quantity = quantity;
        Price = price;
    }

    public static Product operator +(Product p, int value)
    {
        p.Quantity += value;
        return p;
    }

    public static Product operator -(Product p, int value)
    {
        p.Quantity -= value;
        return p;
    }

    public static bool operator ==(Product a, Product b)
    {
        return a.Price == b.Price;
    }

    public static bool operator !=(Product a, Product b)
    {
        return a.Price != b.Price;
    }

    public static bool operator >(Product a, Product b)
    {
        return a.Quantity > b.Quantity;
    }

    public static bool operator <(Product a, Product b)
    {
        return a.Quantity < b.Quantity;
    }

    public override bool Equals(object obj)
    {
        if (obj is Product)
            return Price == ((Product)obj).Price;

        return false;
    }

    public override int GetHashCode()
    {
        return Price.GetHashCode();
    }
}

class Program
{
    static void Main()
    {
        Product p1 = new Product("Хліб", 10, 25);
        Product p2 = new Product("Молоко", 15, 25);

        p1 = p1 + 5;
        p2 = p2 - 3;

        Console.WriteLine(p1.Name + ": " + p1.Quantity);
        Console.WriteLine(p2.Name + ": " + p2.Quantity);

        Console.WriteLine("Однакова ціна: " + (p1 == p2));
        Console.WriteLine("Перша кількість більша: " + (p1 > p2));
    }
}
