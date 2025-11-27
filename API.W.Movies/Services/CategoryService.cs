using API.W.Movies.DAL.Models;
using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;
using AutoMapper;

namespace API.W.Movies.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<ICollection<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _categoryRepository.GetCategoriesAsync();
            return _mapper.Map<ICollection<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetCategoryAsync(int id)
        {
            var category = await _categoryRepository.GetCategoryAsync(id);

            if (category == null)
                return null;

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CategoryCreateUpdateDto dto)
        {
            var exists = await _categoryRepository.CategoryExistsByNameAsync(dto.Name);

            if (exists)
                throw new InvalidOperationException($"Ya existe una categoría con el nombre '{dto.Name}'.");

            var category = _mapper.Map<Category>(dto);
            var created = await _categoryRepository.CreateCategoryAsync(category);

            if (!created)
                throw new Exception("Ocurrió un error al crear la categoría.");

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(int id, CategoryCreateUpdateDto dto)
        {
            var existing = await _categoryRepository.GetCategoryAsync(id);

            if (existing == null)
                throw new InvalidOperationException($"No se encontró la categoría con ID {id}.");

            var nameExists = await _categoryRepository.CategoryExistsByNameAsync(dto.Name);

            if (nameExists && dto.Name != existing.Name)
                throw new InvalidOperationException($"Ya existe una categoría con el nombre '{dto.Name}'.");

            _mapper.Map(dto, existing);

            var updated = await _categoryRepository.UpdateCategoryAsync(existing);

            if (!updated)
                throw new Exception("Ocurrió un error al actualizar la categoría.");

            return _mapper.Map<CategoryDto>(existing);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var exists = await _categoryRepository.GetCategoryAsync(id);

            if (exists == null)
                throw new InvalidOperationException($"No se encontró la categoría con ID {id}.");

            return await _categoryRepository.DeleteCategoryAsync(id);
        }
    }
}
