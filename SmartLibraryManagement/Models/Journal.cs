using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibraryManagement.Models
{
    public class Journal: LibraryItem
    {
        public string Category { get; set; }

        public int SheetCount { get; set; }

        public Journal(string title, string category,int sheetCount,decimal price):base(title,price)
        {
            Category = category;
            SheetCount = sheetCount;

        }

        public override void GetDetails()
        {
            Console.WriteLine($"[Jurnal] ID: {Id}, Ad: {Title}, Kateqoriya: {Category}, Sehife: {SheetCount},Qiymet: {BasePrice}AZN");
        }


    }
}
