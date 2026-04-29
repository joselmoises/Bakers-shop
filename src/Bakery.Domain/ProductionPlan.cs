using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bakery.Domain
{
    public class ProductionPlan
    {
        public int Id { get; private set; }
        public DateTime Date { get; private set; }

        private readonly List<ProductionItem> _items = new();
        public IReadOnlyCollection<ProductionItem> Items => _items;

        public ProductionPlan(DateTime date)
        {
            Date = date;
        }
    }
}