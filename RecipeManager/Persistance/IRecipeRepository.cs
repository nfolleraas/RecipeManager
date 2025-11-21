using RecipeManager.Models;

namespace RecipeManager.Persistance
{
    public interface IRecipeRepository
    {
        void Add(Recipe recipe);
        List<Recipe> GetAll();
        Recipe? Get(int id);
        void Update(Recipe updatedRecipe);
        void Delete(int id);
    }
}
