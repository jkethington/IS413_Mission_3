using System;
using System.Collections.Generic;
using System.Text;

namespace Mission_3_FoodPantry
{
    public class foodItem
    {
        public string Name;
        public string Category;
        public int Quantity;
        public DateTime expirationDate;

        public foodItem(string name, string category, int quantity, DateTime expirationdate) 
        {
            Name = name;
            Category = category;
            Quantity = quantity;
            expirationDate = expirationdate;
        }
    }
}
