using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    public class DiscountedItem : Item
    {
       private double item_discount;
       private double discounted_price;
       private double payment_amount;
       private double change;

       public DiscountedItem(string name, double price, int quantity, double discount)  : base (name, price, quantity)
       {
            item_name = name;
            item_price = price;
            item_quantity = quantity;
            item_discount = discount * 0.01;
       }

        public override double getTotalPrice()
        {
            discounted_price = item_total_price * item_discount;
            payment_amount = item_total_price - discounted_price;
            return payment_amount;
        }

        public override void setPayment(double amount)
        {
            change = amount - payment_amount;
        }
        public double getChange()
        {
            return change;
        }
    }
}
