using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bakery.Domain
{
    public class Ingredient
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Unit { get; private set; } // kg, g, L
    }
}