using SmartLibraryManagement.Helper;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SmartLibraryManagement.Models
{
    public abstract class LibraryItem
    {
        private static int _id = 1;

        public int Id { get; set; }

        private string title;
        public string Title { get; set; }

        private decimal _basePrice;

        public decimal BasePrice
        {
            get { return _basePrice; }
            set
            {
                if ( value<0)
                {
                    _basePrice = 0;

                    
                }
                else
                {
                    _basePrice = value;
                }
            }

        }
            
        public LibraryItem(string title,decimal price)
        {
            Id = _id++;
            Title = title;
            BasePrice = price;

            LibrarySettings.TotalItemsCreated++;
            
        }


        public abstract void GetDetails();
    }
}
