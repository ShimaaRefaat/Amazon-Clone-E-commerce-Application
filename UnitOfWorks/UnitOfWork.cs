using project.Interfaces;
using project.Models;
using project.Repository;

namespace project.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        AmazonCloneDBContext amazon;

        public UnitOfWork(AmazonCloneDBContext _amazon)
        {
            amazon = _amazon;
        }
       
        public ICategoryRepository CategoryRepository => _categoryRepository ??= new CategoryRepository(amazon);
        public IProductRepository ProductRepository => _productRepository ??= new ProductRepository(amazon);

        public ISubCategoryRepository SubCategoryRepository => _subCategoryRepository ??= new SubCategoryRepository(amazon);



       
        private ICategoryRepository _categoryRepository;
        private IProductRepository _productRepository;
        private ISubCategoryRepository _subCategoryRepository;

        public async Task SaveAsync()
        {
            await amazon.SaveChangesAsync();
        }
    }
}