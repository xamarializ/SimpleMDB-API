using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class MockActorMovieService : IActorMovieService
    {
        private readonly IActorMovieRepository actorMovieRepository;

        public MockActorMovieService(IActorMovieRepository actorMovieRepository)
        {
            this.actorMovieRepository = actorMovieRepository;
        }

        public async Task<Result<PagedResult<(ActorMovie, Movie)>>> ReadAllMoviesByActor(int actorId, int page, int size)
        {
            var pagedResult = await actorMovieRepository.ReadAllMoviesByActor(actorId, page, size);

            var result = pagedResult == null
                ? new Result<PagedResult<(ActorMovie, Movie)>>(new Exception("No results found."))
                : new Result<PagedResult<(ActorMovie, Movie)>>(pagedResult);

            return await Task.FromResult(result);
        }

        public async Task<Result<PagedResult<(ActorMovie, Actor)>>> ReadAllActorsByMovie(int movieId, int page, int size)
        {
            var pagedResult = await actorMovieRepository.ReadAllActorsByMovie(movieId, page, size);

            var result = pagedResult == null
                ? new Result<PagedResult<(ActorMovie, Actor)>>(new Exception("No results found."))
                : new Result<PagedResult<(ActorMovie, Actor)>>(pagedResult);

            return await Task.FromResult(result);
        }

        public async Task<Result<List<Actor>>> ReadAllActors()
        {
            var actors = await actorMovieRepository.ReadAllActors();

            var result = (actors == null || actors.Count == 0)
                ? new Result<List<Actor>>(new Exception("No results found."))
                : new Result<List<Actor>>(actors);

            return await Task.FromResult(result);
        }

        public async Task<Result<List<Movie>>> ReadAllMovies()
        {
            var movies = await actorMovieRepository.ReadAllMovies();

            var result = (movies == null || movies.Count == 0)
                ? new Result<List<Movie>>(new Exception("No results found."))
                : new Result<List<Movie>>(movies);

            return await Task.FromResult(result);
        }

        public async Task<Result<ActorMovie>> Create(int actorId, int movieId, string roleName)
        {
            var actorMovie = await actorMovieRepository.Create(actorId, movieId, roleName);

            var result = actorMovie == null
                ? new Result<ActorMovie>(new Exception("Could not create actor-movie link."))
                : new Result<ActorMovie>(actorMovie);

            return await Task.FromResult(result);
        }

        public async Task<Result<ActorMovie>> Delete(int id)
        {
            var actorMovie = await actorMovieRepository.Delete(id);

            var result = actorMovie == null
                ? new Result<ActorMovie>(new Exception("Could not delete actor-movie link."))
                : new Result<ActorMovie>(actorMovie);

            return await Task.FromResult(result);
        }
    }
}
