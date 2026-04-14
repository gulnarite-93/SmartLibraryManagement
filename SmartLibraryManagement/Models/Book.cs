using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibraryManagement.Models
{
    public class Book:LibraryItem
    {
        private string author;
        public string Author { get; set; }

        private int pageCount;
        public int PageCount { get; set; }

        public Book(string title, string author,int pageCount,decimal price):base(title,price)
        {
            Author = author;
            PageCount = pageCount;
        }

        public override void GetDetails()
        {
            Console.WriteLine( $"[Kitab] ID: {Id},Ad: {Title}, Muellif:{Author}, Sehife: {PageCount},Qiymet:{BasePrice} AZN");
        }
    }
}
