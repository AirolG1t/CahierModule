using System;

namespace WindowsFormsApp3
{
    public abstract class Item
    {
        protected string item_name;
        protected double item_price;
        protected int item_quantity;
        protected double item_total_price;

        public Item(string name, double price, int quantity)
        {
            item_name = name;
            item_price = price;
            item_quantity = quantity;
            item_total_price = price * quantity;
        }
        public abstract double getTotalPrice();
        public abstract void setPayment(double amount);
    }
}
