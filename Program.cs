using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region kalkulyator
            //Console.WriteLine("1 Toplama");
            //Console.WriteLine("2 Cixma");
            //Console.WriteLine("3 Vurma");
            //Console.WriteLine("4 Bolme");

            //Console.WriteLine("Reqemi sec");
            //int action = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Birinci ededi yaz");
            //int a = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Ikinci ededi yaz");
            //int b = Convert.ToInt32(Console.ReadLine());

            //int result = 0;
            //switch (action)
            //{
            //    case 1:
            //        {
            //            result = Toplama(a, b);
            //            break;
            //        }

            //    case 2:
            //        {
            //            result = Cixma(a, b);
            //            break;
            //        }

            //    case 3:
            //        {
            //            result = Vurma(a, b);
            //            break;
            //        }

            //    case 4:
            //        {
            //            result = Bolme(a, b);
            //            break;
            //        }

            //    default:
            //        Console.WriteLine("Sehv reqemdir");
            //        break;
            //}
            //Console.WriteLine(result);
            #endregion

            #region Ortalama qiymetin tapilmasi
            //int[] number = new int[5];
            //int sum = 0;
            //Console.WriteLine("5 eded daxil edin");
            //for (int i = 0; i < 5; i++)
            //{
            //    number[i] = Convert.ToInt32(Console.ReadLine());

            //    sum += number[i];
            //}
            //double avarage = sum / 5;
            //Console.WriteLine( "Orta qiymet: " + avarage);
            #endregion

            #region Duzbucaqlinin sahe/perimetri
            //Console.WriteLine("Eni daxil edin:");
            //double en = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Uzunu daxil edin:");
            //double uzun = Convert.ToDouble(Console.ReadLine());

            //double perimetr = (en + uzun) * 2;
            //double sahe = en * uzun;
            //Console.WriteLine("Duzbucaqlinin perimetri: " + perimetr);
            //Console.WriteLine("Duzbucaqlinin sahesi: " + sahe);
            #endregion

            #region Vurma cedveli
            //Console.WriteLine("Reqemi yaz");
            //int num = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(num + " vurma cedveli" + "\n");
            //for (int i = 0; i <= 10; i++)
            //{
            //    Console.WriteLine(num + "x" + i + " = " + (num * i));
            //}
            #endregion

            #region Telebelerin orta bali
            //Student[] students = new Student[3];
            //for (int i = 0; i < students.Length; i++)
            //{
            //    Console.WriteLine("telebenin adi");
            //    string name = Console.ReadLine();

            //    Console.WriteLine("telebenin bali");
            //    double point = Convert.ToDouble(Console.ReadLine());

            //    Student student = new Student(name, point);

            //    students[i] = student;
            //}
            //Console.WriteLine($"Telebelerin ortalamasi {CalculateStudentAvrg(students)}");
            #endregion

            #region Telebe tapsirigi
            //Student[] students = new Student[3];
            //for (int i = 0; i < students.Length; i++)
            //{
            //    Console.WriteLine("Adi daxil edin");
            //    string fullname = Console.ReadLine();

            //    Console.WriteLine("Yasini daxil edin");
            //    byte age = Convert.ToByte(Console.ReadLine());

            //    Console.WriteLine("Qrupu daxil edin");
            //    string groupname = Console.ReadLine();

            //    Student student = new Student(fullname,groupname, age);
            //    students[i] = student;
            //    Console.WriteLine($"Dogum gunu {Student.GetBirthdayYear(student)}");
            //}
            //Console.WriteLine("Qrup nomresinin tapilmasi");
            //string findgroup = Console.ReadLine();
            //Console.WriteLine($"Qrupda {Student.GetGroup(findgroup, students)}");
            #endregion

            #region Product tapsirigi
            //Product product = new Product("Corek", 15, 3);
            //product.GEtTotalPrice();
            //Console.WriteLine(product.Code);
            //Console.WriteLine(product.TotalPrice);
            #endregion

            #region Book tapsirigi
            //Book[] books = new Book[3];

            ////dinamik usulla asagidaki kimi
            //for (int i = 0; i < books.Length; i++)
            //{
            //    Console.WriteLine("Kitabin adini yazin");
            //    string Name = Console.ReadLine();

            //    Console.WriteLine("Muellifin adini yazin");
            //    string AuthorName = Console.ReadLine();

            //    Console.WriteLine("Sehife sayini yazin");
            //    int Page = Convert.ToInt32(Console.ReadLine());

            //    Book book = new Book(Name, AuthorName, Page);
            //    books[i] = book;
            //}

            ////elle daxil etdikde
            //Book book1 = new Book("Sefiller", "Da Vinci", 200);
            //Book book2 = new Book("Varlilar", "Aqata Kristi", 100);
            //Book book3 = new Book("Xefiyye", "Elxan Elatli", 100);
            //books[0] = book1;
            //books[1] = book2;
            //books[2] = book3;
            //for (int i = 0; i < books.Length; i++)
            //{
            //    Console.WriteLine($"{books[i].Name} - {books[i].AuthorName} - {books[i].Id} - {books[i].PageCount}");
            //}
            #endregion
        }
        #region Kalkulyator
        //public static int Toplama(int a, int b)
        //{
        //    int result = a + b;
        //    return result;
        //}
        //public static int Cixma(int a, int b)
        //{
        //    int result = a - b;
        //    return result;
        //}
        //public static int Vurma(int a, int b)
        //{
        //    int result = a * b;
        //    return result;
        //}
        //public static int Bolme(int a, int b)
        //{
        //    int result = a % b;
        //    return result;
        //}
        #endregion

        #region Telebelerin orta bali
        //public static double CalculateStudentAvrg(Student[] students)
        //{
        //    double sum = 0;
        //    foreach (var item in students)
        //    {
        //        sum += item.Point;
        //    }
        //    return sum / students.Length;
        //}
        #endregion
    }
    #region Telebelerin orta bali && Telebe tapsirigi
    public class Student
    {
        #region Telebelerin orta bali
        //public string FullName ;
        //public double Point;
        //public Student(string fullname, double point)
        //{
        //    this.FullName = fullname;
        //    this.Point = point;
        #endregion

        #region Telebe tapsirigi
        //public string FullName;
        //public string GroupId;
        //public byte Age;

        //public Student(string fullname,string groupid,byte age)
        //{
        //    FullName = fullname;
        //    GroupId = groupid;
        //    Age = age;
        //}

        //public static int GetBirthdayYear(Student student)
        //{
        //    return DateTime.Now.Year - student.Age;
        //}

        //public static int GetGroup(string group, Student[] student)
        //{
        //    int existgroup = 0;
        //    foreach (var item in student)
        //    {
        //        if (item.GroupId == group)
        //        {
        //            existgroup++;
        //        }
        //    }
        //    return existgroup;
        //}
        #endregion
    }
    #endregion

    #region Product tapsirigi
    public class Product
    {
        //public string Name;
        //public double Price;
        //public double DiscountedPrice;
        //public string Code;
        //public static int No = 100;
        //public double TotalPrice;

        //public Product(string name, double price, double discountedprice)
        //{
        //    Name = name;
        //    Price = price;
        //    DiscountedPrice = discountedprice;
        //    string firstletter = name.Substring(0, 1);
        //    No++;
        //    Code = firstletter + No;
        //}
        //public double GEtTotalPrice()
        //{
        //    double finddiscount = (Price * DiscountedPrice) / 100;
        //    TotalPrice = Price - finddiscount;
        //    return TotalPrice;

        //}
    }
    #endregion

    #region Book tapsirigi
    public class Book
    {
        //public string Name;
        //public string AuthorName;
        //public int PageCount;
        //public string Id;
        //public int No = 50;

        //public Book(string name, string authorname, int pagecount)
        //{
        //    Name = name;
        //    AuthorName = authorname;
        //    PageCount = pagecount;
        //    string firstletter = name.Substring(0, 2);
        //    No++;
        //    Id = firstletter + No;
        //}
    }
    #endregion
}