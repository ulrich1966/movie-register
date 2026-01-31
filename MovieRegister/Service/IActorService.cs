using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{


    public interface IActorService
    {
        ActorDAO Create(ActorDAO model);
        List<ActorDAO> Read();
        ActorDAO Read(int id);
        ActorDAO Update(ActorDAO model);
        void Delete(ActorDAO model);
        ActorDAO findByFirstName(string name);
        ActorDAO findByName(string name);
    }

}