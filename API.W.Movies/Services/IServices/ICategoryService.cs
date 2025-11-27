using API.W.Movies.DAL.Models.Dtos;

namespace API.W.Movies.Services.IServices
{
    public interface ICategoryService
    {
        Task<ICollection<CategoryDto>> GetCategoriesAsync();
        Task<CategoryDto?> GetCategoryAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CategoryCreateUpdateDto dto);
        Task<CategoryDto> UpdateCategoryAsync(int id, CategoryCreateUpdateDto dto);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
