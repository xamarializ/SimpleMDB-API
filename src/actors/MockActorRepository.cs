using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using SimpleMDB.shared;

namespace SimpleMDB.Repositories
{
    public class MockActorRepository : IActorRepository
    {
        private List<Actor> actors;
        private int idCount;

        public MockActorRepository()
        {
            actors = new List<Actor>();
            idCount = 0;

            var firstNames = new[]
            {
                "James", "Mark", "John", "Patricia", "Robert", "Jennifer", "Michael", "Linda",
                "William", "Elizabeth", "David", "Barbara", "Richard", "Susan", "Joseph", "Jessica",
                "Thomas", "Sarah", "Charles", "Karen", "Christopher", "Nancy", "Daniel", "Lisa",
                "Matthew", "Margaret", "Anthony", "Betty", "Donald", "Sandra", "Mark", "Ashley",
                "Paul", "Kimberly", "Steven", "Donna", "Andrew", "Emily", "Kenneth", "Carol",
                "George", "Michelle", "Joshua", "Carol", "Kevin", "Amanda", "Brian", "Melissa",
                "Edward", "Rebecca", "Ronald", "Stephanie", "Timothy", "Laura", "Jason", "Helen",
                "Jeffrey", "Amy", "Eric", "Shirley", "Stephen", "Angela", "Jacob", "Anna",
                "Larry", "Brenda", "Justin", "Pamela", "Scott", "Nicole", "Brandon", "Emma",
                "Benjamin", "Samantha", "Samuel", "Katherine", "Gregory", "Christine", "Frank",
                "Debra", "Alexander", "Rachel", "Raymond", "Catherine", "Patrick", "Carolyn",
                "Jack", "Janet", "Dennis", "Ruth", "Peter", "Heather"
            };

            var lastNames = new[]
            {
                "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis",
                "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson",
                "Moore", "Taylor", "Jackson", "Martin", "Lee", "Perez", "Thompson", "White",
                "Harris", "Sanchez", "Clark", "Ramirez", "Lewis", "Robinson", "Walker", "Young",
                "Allen", "King", "Wright", "Scott", "Torres", "Nguyen", "Hill", "Flores", "Green",
                "Adams", "Nelson", "Baker", "Hall", "Rivera", "Campbell", "Mitchell",
                "Carter", "Roberts", "Gomez", "Phillips", "Evans", "Turner", "Diaz", "Parker",
                "Cruz", "Edwards", "Collins", "Ortiz", "Morgan", "Cooper", "Peterson", "Bailey",
                "Reed", "Kelly", "Howard", "Ramos", "Kim", "Cox", "Ward", "Richardson",
                "Watson", "Brooks", "Chavez", "Wood", "James", "Bennett", "Gray", "Mendoza",
                "Ruiz", "Hughes", "Price", "Alvarez", "Castillo", "Sanders", "Patel", "Myers",
                "Long", "Ross", "Foster", "Jimenez"
            };

            var highlights = new[]
            {
                "drama and action films",
                "comedies and musicals",
                "independent art-house features",
                "television and streaming series",
                "blockbuster sci-fi movies",
                "historical horror genres",
                "multi-hero film franchises",
                "romantic comedies",
                "stage and screen productions"
            };

            var random = new Random();

            int limit = Math.Min(firstNames.Length, lastNames.Length);
            for (int i = 0; i < limit; i++)
           {
                float rating = (float)Math.Round(random.NextDouble() * 10, 1);
                
                string career = highlights[i % highlights.Length];

 
                string bio = $"{firstNames[i]} {lastNames[i]} is an actor known for their work in {career}. " +
                     "Over their career, they have garnered critical acclaim and a devoted fan base.";

                actors.Add(new Actor(idCount++, firstNames[i], lastNames[i], bio, rating));
            }
        }

        public async Task<PagedResult<Actor>> ReadAll(int page, int size)
        {
            int totalCount = actors.Count;
            int start = Math.Clamp((page - 1) * size, 0, totalCount);
            int length = Math.Clamp(size, 0, totalCount - start);
            List<Actor> values = actors.Skip(start).Take(length).ToList();
            var pagedResult = new PagedResult<Actor>(values, totalCount);
            return await Task.FromResult(pagedResult);
        }

        public async Task<Actor?> Create(Actor actor)
        {
            actor.Id = idCount++;
            actors.Add(actor);
            return await Task.FromResult(actor);
        }

        public async Task<Actor?> Read(int id)
        {
            Actor? actor = actors.FirstOrDefault(u => u.Id == id);
            return await Task.FromResult(actor);
        }

        public async Task<Actor?> Update(int id, Actor newActor)
        {
            Actor? actor = actors.FirstOrDefault(u => u.Id == id);
            if (actor != null)
            {
                actor.Firstname = newActor.Firstname;
                actor.Lastname = newActor.Lastname;
                actor.Bio = newActor.Bio;
                actor.Rating = newActor.Rating;
            }
            return await Task.FromResult(actor);
        }

        public async Task<Actor?> Delete(int id)
        {
            Actor? actor = actors.FirstOrDefault(u => u.Id == id);
            if (actor != null)
            {
                actors.Remove(actor);
            }
            return await Task.FromResult(actor);
        }
    }
}
