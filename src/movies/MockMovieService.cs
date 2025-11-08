using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class MockMovieService : IMovieService
    {
        private readonly IMovieRepository movieRepository;

        public MockMovieService(IMovieRepository movieRepository)
        {
            this.movieRepository = movieRepository;
        }

        public async Task<Result<PagedResult<Movie>>> ReadAll(int page, int size)
        {
            var pagedResult = await movieRepository.ReadAll(page, size);

            var result = (pagedResult == null)
                ? new Result<PagedResult<Movie>>(new Exception("No results found"))
                : new Result<PagedResult<Movie>>(pagedResult);

            return await Task.FromResult(result);
        }

        public async Task<Result<Movie>> Create(Movie movie)
        {
            if (string.IsNullOrWhiteSpace(movie.Title))
            {
                return new Result<Movie>(new Exception("Title cannot be empty."));
            }
            else if (movie.Title.Length > 256)
            {
                return new Result<Movie>(new Exception("Title cannot have more than 256 characters."));
            }
            else if (!int.TryParse(movie.Year, out int parsedYear))
            {
                return new Result<Movie>(new Exception("Year must be a number."));
            }
            else if (parsedYear > DateTime.Now.Year)
            {
                return new Result<Movie>(new Exception("Year cannot be in the future."));
            }

            Movie? createdMovie = await movieRepository.Create(movie);

            var result = (createdMovie == null)
                ? new Result<Movie>(new Exception("Movie could not  e created"))
                : new Result<Movie>(createdMovie);

            return await Task.FromResult(result);
        }

        public async Task<Result<Movie>> Read(int id)
        {
            Movie? movie = await movieRepository.Read(id);

            var result = (movie == null)
                ? new Result<Movie>(new Exception("Movie could not be read"))
                : new Result<Movie>(movie);

            return await Task.FromResult(result);
        }

        public async Task<Result<Movie>> Update(int id, Movie newMovie)
        {
            if (string.IsNullOrWhiteSpace(newMovie.Title))
            {
                return new Result<Movie>(new Exception("Title cannot be empty."));
            }
            else if (newMovie.Title.Length > 256)
            {
                return new Result<Movie>(new Exception("Title cannot have more than 256 characters."));
            }
            else if (!int.TryParse(newMovie.Year, out int parsedYear))
            {
                return new Result<Movie>(new Exception("Year must be a number."));
            }
            else if (parsedYear > DateTime.Now.Year)
            {
                return new Result<Movie>(new Exception("Year cannot be in the future."));
            }

            Movie? movie = await movieRepository.Update(id, newMovie);

            var result = (movie == null)
                ? new Result<Movie>(new Exception("Movie could not be updated"))
                : new Result<Movie>(movie);

            return await Task.FromResult(result);
        }

        public async Task<Result<Movie>> Delete(int id)
        {
            Movie? movie = await movieRepository.Delete(id);

            var result = (movie == null)
                ? new Result<Movie>(new Exception("Movie could not be deleted"))
                : new Result<Movie>(movie);

            return await Task.FromResult(result);
        }
    }
}
