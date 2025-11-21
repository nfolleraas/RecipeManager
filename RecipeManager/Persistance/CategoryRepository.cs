using RecipeManager.Data;
using RecipeManager.Models;

namespace RecipeManager.Persistance
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly RecipeManagerContext _context;
        public CategoryRepository(RecipeManagerContext context)
        {
            _context = context;
        }

        public void Add(Category category)
        {
            if (category != null)
            {
                _context.Categories.Add(category);
                _context.SaveChanges();
            }
        }

        public List<Category> GetAll()
        {
            return _context.Categories.ToList();
        }

        public Category? Get(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return null;
            }

            return category;
        }

        public void Update(Category updatedCategory)
        {
            if (updatedCategory == null)
            {
                return;
            }

            _context.Categories.Update(updatedCategory);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var category = Get(id);

            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }
    }
}
