using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class MockActorService : IActorService
    {
        private readonly IActorRepository actorRepository;

        public MockActorService(IActorRepository actorRepository)
        {
            this.actorRepository = actorRepository;
        }

        public async Task<Result<PagedResult<Actor>>> ReadAll(int page, int size)
        {
            var paged = await actorRepository.ReadAll(page, size);
            return await Task.FromResult(new Result<PagedResult<Actor>>(paged));
        }

        public async Task<Result<Actor>> Create(Actor actor)
        {
            var created = await actorRepository.Create(actor);
            return created == null ? new Result<Actor>(new Exception("Could not create actor")) : new Result<Actor>(created);
        }

        public async Task<Result<Actor>> Read(int id)
        {
            var actor = await actorRepository.Read(id);
            return actor == null ? new Result<Actor>(new Exception("Actor not found")) : new Result<Actor>(actor);
        }

        public async Task<Result<Actor>> Update(int id, Actor newActor)
        {
            var updated = await actorRepository.Update(id, newActor);
            return updated == null ? new Result<Actor>(new Exception("Actor not found")) : new Result<Actor>(updated);
        }

        public async Task<Result<Actor>> Delete(int id)
        {
            var deleted = await actorRepository.Delete(id);
            return deleted == null ? new Result<Actor>(new Exception("Actor not found")) : new Result<Actor>(deleted);
        }
    }
}
