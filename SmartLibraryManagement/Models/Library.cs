using SmartLibraryManagement.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibraryManagement.Models
{
    public class Library:ILibraryManager
    {
        public int LibraryLimit { get; set; }

        public List<LibraryItem> Items = new List<LibraryItem>();

        public Library(int limit)
        {
            LibraryLimit = limit;

        }

        public void AddItem(LibraryItem item)
        {
            if(Items.Count<LibraryLimit)
            {
                Items.Add(item);
            }
            else
            {
                Console.WriteLine("Limit dolub!");

            }
        }

        public void RemoveItem(int id)
        {
            Items.RemoveAll(x => x.Id == id);

        }

        public void ShowAllItems()
        {
            foreach (var item in Items)
            {
                item.GetDetails();
                
            }
        }


    }
}
