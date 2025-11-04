using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly List<Category> _categories;
        private readonly List<Book> _books;

        public CategoryService(List<Book> books)
        {
            _categories = new List<Category>();
            _books = books;
        }

        public void AddCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            if (_categories.Any(c => c.Id == category.Id))
                throw new InvalidOperationException("Category with the same ID already exists.");

            _categories.Add(category);
        }

        public bool RemoveCategory(int categoryId)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);
            if (category == null)
                return false;

            _categories.Remove(category);
            return true;
        }

        public bool UpdateCategory(int categoryId, string name, string description)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);
            if (category == null)
                return false;

            category.UpdateInfo(name, description);
            return true;
        }

        public IEnumerable<Category> ListAllCategories()
        {
            return _categories;
        }

        public Category? GetCategoryById(int categoryId)
        {
            return _categories.FirstOrDefault(c => c.Id == categoryId);
        }

        public IEnumerable<Book> ListBooksByCategory(int categoryId)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);
            if (category == null)
                return Enumerable.Empty<Book>();

            return _books.Where(b => b.Category.Id == categoryId);
        }
    }
}
