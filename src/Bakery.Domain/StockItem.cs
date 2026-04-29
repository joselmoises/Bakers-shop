using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bakery.Domain
{
    public class StockItem
    {
        public int IngredientId { get; private set; }
        public decimal Quantity { get; private set; }

        public void Add(int quantity)
        {
            Quantity += quantity;
        }
        public void Consume(int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Invalid Quantity");

            Quantity -= quantity;
        }
    }
}