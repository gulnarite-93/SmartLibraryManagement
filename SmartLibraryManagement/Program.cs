using SmartLibraryManagement.Helper;
using SmartLibraryManagement.Models;
using System.Xml.Serialization;

namespace SmartLibraryManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kitabxana limitini daxil edin:");
            int limit = int.Parse(Console.ReadLine());
            Library myLibrary = new Library(limit);
            string choice;


            do
            {
                Console.WriteLine("---Menu---");
                Console.WriteLine("1.Kitab elave et");
                Console.WriteLine("2.Jurnal elave et");
                Console.WriteLine("3.Hamisini goster");
                Console.WriteLine("4.Cixis");

                Console.WriteLine("Seciminiz: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Ad: ");
                        string bTitle = Console.ReadLine();
                        Console.WriteLine("Qiymet: ");
                        decimal bPrice = decimal.Parse(Console.ReadLine());
                        Console.WriteLine("Muellif: ");
                        string author = Console.ReadLine();
                        Console.WriteLine("Sehife: ");
                        int pages = int.Parse(Console.ReadLine());
                        myLibrary.AddItem(new Book(bTitle, author, pages, bPrice));
                        break;

                    case "2":
                        Console.WriteLine("Ad: ");
                        string jTitle = Console.ReadLine();
                        Console.WriteLine("Qiymet: ");
                        decimal jPrice = decimal.Parse(Console.ReadLine());
                        Console.WriteLine("Kateqoriya: ");
                        string cat = Console.ReadLine();
                        Console.WriteLine("Sehife: ");
                        int sheets = int.Parse(Console.ReadLine());
                        myLibrary.AddItem(new Journal(jTitle, cat, sheets, jPrice));
                        break;

                    case "3":
                        myLibrary.ShowAllItems();
                        Console.WriteLine($"Yaradilan obyekt sayi: {LibrarySettings.TotalItemsCreated}");
                        break;

                    case "4":
                        Console.WriteLine("Cixis");
                        break;

                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;


                }

               


            }

            while (choice != "4");



        }
    }
}
