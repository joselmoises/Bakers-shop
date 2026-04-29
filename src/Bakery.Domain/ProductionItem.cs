using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bakery.Domain
{
    public class ProductionItem
    {
        public int ProductId { get; private set; }
        public decimal Quantity { get; private set; }

        public ProductionItem(int productId, decimal quantity)
        {
            if (quantity <= 0)
                throw new Exception("Invalid Quantity");

            Quantity = quantity;
            ProductId = productId;
        }
    }
}