using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace recipesDATA.Entities
{
    public class User : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // Връзка "едно към много" с Recipe (автор на рецептите)
        public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();

        // Връзка "много към много" с FavoriteRecipe (любими рецепти)
        public ICollection<FavoriteRecipe> FavoriteRecipes { get; set; } = new List<FavoriteRecipe>();
    }
}
