using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bakery.Domain
{
    public class RecipeIngredient
    {
        public int RecipeId { get; private set; }
        public int IngredientId { get; private set; }
        public decimal Quantity { get; private set; }

        public RecipeIngredient(int ingredient, int quantity, int recipeId)
        {
            if (quantity <= 0)
                throw new Exception("Invalid Quantity");

            IngredientId = ingredient;
            Quantity = quantity;
            RecipeId = recipeId;
        }
    }
}