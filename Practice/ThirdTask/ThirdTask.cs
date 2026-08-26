using System;
using System.Collections.Generic;
using System.Text;
using static Practice.SecondTask.SecondTask;

namespace Practice.ThirdTask
{
    internal class DiscountedProduct : Product
    {
        private decimal _discount;

        public decimal Discount
        {
            get => _discount;
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }

                _discount = value;
            }
        }

        public decimal PromotionalPrice
        {
            get => Price - Price * Discount / 100;
        }

        public DiscountedProduct(
            string name,
            string manufacturer,
            decimal price,
            int shelfLife,
            DateTime productionDate,
            decimal discount)
            : base(name, manufacturer, price, shelfLife, productionDate)
        {
            Discount = discount;
        }

        public override string ToString()
        {
            return base.ToString() + "\n" +
                   $"Скидка: {Discount}%\n" +
                   $"Акционная цена: {PromotionalPrice:F2} руб.";
        }
    }
}
