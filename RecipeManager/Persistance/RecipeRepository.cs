using RecipeManager.Data;
using RecipeManager.Models;

namespace RecipeManager.Persistance
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly RecipeManagerContext _context;
        public RecipeRepository(RecipeManagerContext context)
        {
            _context = context;
        }

        public void Add(Recipe recipe)
        {
            if (recipe != null)
            {
                _context.Recipes.Add(recipe);
                _context.SaveChanges();
            }
        }

        public List<Recipe> GetAll()
        {
            return _context.Recipes.ToList();
        }

        public Recipe? Get(int id)
        {
            var recipe = _context.Recipes.FirstOrDefault(c => c.Id == id);

            if (recipe == null)
            {
                return null;
            }

            return recipe;
        }

        public void Update(Recipe updatedRecipe)
        {
            if (updatedRecipe == null)
            {
                return;
            }

            _context.Recipes.Update(updatedRecipe);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var recipe = Get(id);

            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                _context.SaveChanges();
            }
        }
    }
}
