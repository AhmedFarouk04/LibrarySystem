using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Interfaces
{
    public interface ICategoryService
    {
        void AddCategory(Category category);
        bool RemoveCategory(int categoryId);
        bool UpdateCategory(int categoryId, string name, string description);
        IEnumerable<Category> ListAllCategories();
        Category? GetCategoryById(int categoryId);
        IEnumerable<Book> ListBooksByCategory(int categoryId);
    }
}
