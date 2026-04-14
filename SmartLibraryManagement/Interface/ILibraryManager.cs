using SmartLibraryManagement.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibraryManagement.Interface
{
    public interface ILibraryManager
    {
        void AddItem(LibraryItem item);
        void RemoveItem(int id);

        void ShowAllItems();


    }
}
