using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibraryManagement.Helper
{
    public static class LibrarySettings
    {
        public static int TotalItemsCreated { get; set; } = 0;

        public static decimal CalculateTax(decimal price)
        {
            return price * 0.18m;
        }

    }
}
