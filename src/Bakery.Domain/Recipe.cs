using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bakery.Domain
{
    public class Recipe
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }

        private readonly List<RecipeIngredient> _ingredients = new();
        public IReadOnlyCollection<RecipeIngredient> Ingredients => _ingredients;
    }
}