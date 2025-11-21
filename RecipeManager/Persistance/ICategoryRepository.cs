using RecipeManager.Models;

namespace RecipeManager.Persistance
{
    public interface ICategoryRepository
    {
        void Add(Category category);
        List<Category> GetAll();
        Category? Get(int id);
        void Update(Category updatedCategory);
        void Delete(int id);
    }
}
