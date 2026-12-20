using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamBicycle.AppModels
{
    public partial class Products_import
    {
        // Были ли заказы этого товара в предыдущем календарном месяце
        public bool HasOrdersLastMonth()
        {
            DateTime now = DateTime.Now;
            DateTime firstOfThisMonth = new DateTime(now.Year, now.Month, 1);
            DateTime firstOfPrevMonth = firstOfThisMonth.AddMonths(-1);

            return Order_Items.Any(item => item.Orders_import.Дата_заказа >= firstOfPrevMonth
                && item.Orders_import.Дата_заказа < firstOfThisMonth);
        }

        // Цена со скидкой 25%, если заказов за прошлый месяц нет
        public decimal GetDiscountedPrice()
        {
            if (HasOrdersLastMonth())
            {
                return Цена;
            }

            return Цена * 0.75m;
        }
    }
}
