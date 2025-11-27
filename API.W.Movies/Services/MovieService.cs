using API.W.Movies.DAL.Models;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;
using API.W.Movies.DAL.Models.Dtos;
using AutoMapper;

namespace API.W.Movies.Services.IServices
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;

        public MovieService(IMovieRepository movieRepository, IMapper mapper)
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
        }

        public async Task<ICollection<MovieDto>> GetMoviesAsync()
        {
            var movies = await _movieRepository.GetMoviesAsync();
            return _mapper.Map<ICollection<MovieDto>>(movies);
        }

        public async Task<MovieDto?> GetMovieAsync(int id)
        {
            var movie = await _movieRepository.GetMovieAsync(id);
            return _mapper.Map<MovieDto>(movie);
        }

        public async Task<MovieDto> CreateMovieAsync(MovieCreateUpdateDto dto)
        {
            // Validar nombre duplicado
            var exists = await _movieRepository.MovieExistsByNameAsync(dto.Name);
            if (exists)
                throw new InvalidOperationException($"Ya existe una película con el nombre '{dto.Name}'.");

            var movie = _mapper.Map<Movie>(dto);
            movie.CreatedDate = DateTime.UtcNow;

            await _movieRepository.CreateMovieAsync(movie);

            return _mapper.Map<MovieDto>(movie);
        }

        public async Task<MovieDto> UpdateMovieAsync(MovieCreateUpdateDto dto, int id)
        {
            var exists = await _movieRepository.MovieExistsByIdAsync(id);
            if (!exists)
                throw new InvalidOperationException($"No existe una película con ID '{id}'.");

            var movie = _mapper.Map<Movie>(dto);
            movie.Id = id;
            movie.UpdatedDate = DateTime.UtcNow;

            await _movieRepository.UpdateMovieAsync(movie);

            return _mapper.Map<MovieDto>(movie);
        }

        public Task<bool> DeleteMovieAsync(int id)
        {
            return _movieRepository.DeleteMovieAsync(id);
        }

        public Task<bool> MovieExistsByIdAsync(int id)
        {
            return _movieRepository.MovieExistsByIdAsync(id);
        }

        public Task<bool> MovieExistsByNameAsync(string name)
        {
            return _movieRepository.MovieExistsByNameAsync(name);
        }
    }
}
