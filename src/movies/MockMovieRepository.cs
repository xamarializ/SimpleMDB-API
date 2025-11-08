using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class MockMovieRepository : IMovieRepository
    {
        private List<Movie> movies;
        private int idCount;

        public MockMovieRepository()
        {
            movies = new List<Movie>();
            idCount = 0;

            movies.Add(new Movie(idCount++, "Inception", "2010", "A thief enters dreams to steal secrets.", 8.8f));
            movies.Add(new Movie(idCount++, "The Godfather", "1972", "Crime dynasty's aging patriarch passes control to son.", 9.2f));
            movies.Add(new Movie(idCount++, "The Dark Knight", "2008", "Batman faces the Joker in Gotham City.", 9.0f));
        }

        public async Task<PagedResult<Movie>> ReadAll(int page, int size)
        {
            int totalCount = movies.Count;
            int start = Math.Clamp((page - 1) * size, 0, totalCount);
            int length = Math.Clamp(size, 0, totalCount - start);
            List<Movie> values = movies.Skip(start).Take(length).ToList();
            var pagedResult = new PagedResult<Movie>(values, totalCount);
            return await Task.FromResult(pagedResult);
        }

        public async Task<Movie?> Create(Movie movie)
        {
            movie.Id = idCount++;
            movies.Add(movie);
            return await Task.FromResult(movie);
        }

        public async Task<Movie?> Read(int id)
        {
            Movie? movie = movies.FirstOrDefault(u => u.Id == id);
            return await Task.FromResult(movie);
        }

        public async Task<Movie?> Update(int id, Movie newMovie)
        {
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie != null)
            {
                movie.Title = newMovie.Title;
                movie.Year = newMovie.Year;
                movie.Description = newMovie.Description;
                movie.Rating = newMovie.Rating;
            }
            return await Task.FromResult(movie);
        }

        public async Task<Movie?> Delete(int id)
        {
            Movie? movie = movies.FirstOrDefault(u => u.Id == id);
            if (movie != null)
            {
                movies.Remove(movie);
            }
            return await Task.FromResult(movie);
        }
    }
}
