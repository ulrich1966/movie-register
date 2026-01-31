

using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{

    public class ActorService : IActorService
    {


        public ActorService()
        {
        }

        public ActorDAO Create(ActorDAO model)
        {
            return model;
        }

        public void Delete(ActorDAO model)
        {
        }

        public List<ActorDAO> Read() { return new List<ActorDAO>(); }

        public async Task<List<ActorDAO>> ReadAsync()
        {
            return Read();
        }

        public ActorDAO Read(int id) { return new ActorDAO(); }

        public ActorDAO Update(ActorDAO model)
        {
            return model;
        }

        public ActorDAO findByFirstName(string name) { return new ActorDAO(); }

        public ActorDAO findByName(string name) { return new ActorDAO(); }
    }
}
