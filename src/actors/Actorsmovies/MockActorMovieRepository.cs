using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class MockActorMovieRepository : IActorMovieRepository
    {
        private readonly IActorRepository actorRepository;
        private readonly IMovieRepository movieRepository;
        private readonly List<ActorMovie> actorMovies;
        private int idCount;

        public MockActorMovieRepository(IActorRepository actorRepository, IMovieRepository movieRepository)
        {
            this.actorRepository = actorRepository;
            this.movieRepository = movieRepository;
            actorMovies = new List<ActorMovie>();
            idCount = 0;

            var rnd = new Random();
            for (int aid = 0; aid < 50; aid++)
            {
                int count = rnd.Next(5);
                for (int j = 0; j < count; j++)
                {
                    int mid = rnd.Next(50);
                    actorMovies.Add(new ActorMovie(idCount++, aid, mid, "Role"));
                }
            }
        }

    public async Task<PagedResult<(ActorMovie, Movie)>> ReadAllMoviesByActor(int actorId, int page, int size)
        {
            var movieIds = actorMovies.Where(am => am.ActorId == actorId).Select(am => am.MovieId).ToList();
            var movies = new List<(ActorMovie, Movie)>();

            foreach (var am in actorMovies.Where(a => a.ActorId == actorId))
            {
                var movieResult = await movieRepository.Read(am.MovieId);
                if (movieResult != null)
                {
                    movies.Add((am, movieResult));
                }
            }

            int totalCount = movies.Count;
            int start = Math.Clamp((page - 1) * size, 0, totalCount);
            int length = Math.Clamp(size, 0, totalCount - start);
            var values = movies.Skip(start).Take(length).ToList();
            var pagedResult = new PagedResult<(ActorMovie, Movie)>(values, totalCount);
            return await Task.FromResult(pagedResult);
        }

    public async Task<PagedResult<(ActorMovie, Actor)>> ReadAllActorsByMovie(int movieId, int page, int size)
        {
            var ams = actorMovies.Where(am => am.MovieId == movieId).ToList();
            var actors = new List<(ActorMovie, Actor)>();

            foreach (var am in ams)
            {
                var actorResult = await actorRepository.Read(am.ActorId);
                if (actorResult != null)
                {
                    actors.Add((am, actorResult));
                }
            }

            int totalCount = actors.Count;
            int start = Math.Clamp((page - 1) * size, 0, totalCount);
            int length = Math.Clamp(size, 0, totalCount - start);
            var values = actors.Skip(start).Take(length).ToList();
            var pagedResult = new PagedResult<(ActorMovie, Actor)>(values, totalCount);
            return await Task.FromResult(pagedResult);
        }

        public async Task<List<Actor>> ReadAllActors()
        {
            var pagedResult = await actorRepository.ReadAll(1, int.MaxValue);
            return await Task.FromResult(pagedResult.Values);
        }

        public async Task<List<Movie>> ReadAllMovies()
        {
            var pagedResult = await movieRepository.ReadAll(1, int.MaxValue);
            return await Task.FromResult(pagedResult.Values);
        }

        public async Task<ActorMovie?> Create(int actorId, int movieId, string role)
        {
            var actorMovie = new ActorMovie(idCount++, actorId, movieId, role);
            actorMovies.Add(actorMovie);
            return await Task.FromResult<ActorMovie?>(actorMovie);
        }

        public async Task<ActorMovie?> Delete(int id)
        {
            var actorMovie = actorMovies.FirstOrDefault(am => am.Id == id);

            if (actorMovie != null)
            {
                actorMovies.Remove(actorMovie);
                return await Task.FromResult<ActorMovie?>(actorMovie);
            }

            return await Task.FromResult<ActorMovie?>(null);
        }
    }
}