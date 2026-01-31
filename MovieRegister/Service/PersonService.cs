using Microsoft.IdentityModel.Tokens;
using MovieDAOLibrary.Util;
using MovieLibrary.Model.DataAccessLayer;
using MovieRegister.Configuration;

namespace MovieRegister.Service
{

    public class PersonService : IPersonService
    {

        private MovieRegisterContext dbContext = null!;

        public PersonService()
        {

        }

        public PersonService(MovieRegisterContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// Entweder eine neue Person anlegen oder die bereits existierende Person zurückliefern
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public PersonDAO Create(PersonDAO model)
        {
            PersonDAO result = null!;

            try
            {
                if (null != model && !(model.FirstName.IsNullOrEmpty() && model.Name.IsNullOrEmpty()))
                {
                    var results = findByFirstNameAndName(model.FirstName, model.Name);
                    if (!results.IsNullOrEmpty())
                    {
                        if (results.Count > 1)
                        {
                            Console.WriteLine($"Für {model.FirstName} {model.Name} Wurde mehr als ein Datensatz gefunden");
                            result = results.FirstOrDefault();
                        }


                    }
                    else
                    {
                        dbContext.Add(model);
                        dbContext.SaveChanges();
                        if (model.Id == 0)
                        {
                            throw new Exception("Person konnte nicht angelegt werden");

                        }
                        result = model;
                    }
                }
            }
            catch (Exception)
            {
                throw new Exception("Person konnte nicht angelegt werden");
            }

            return result;
        }

        public bool Delete(PersonDAO model)
        {
            bool result = false;

            try
            {
                dbContext.Persons.Remove(model);
                result = true;
            } catch (Exception) {
                throw new Exception("Person konnte nicht gelöscht werden");
            }

            return result;
        }

        public List<PersonDAO>? Read()
        {
            List<PersonDAO> results = null!;

            try
            {
                results = dbContext.Persons.ToList();
                if (results.IsNullOrEmpty()) throw new Exception("Es wurden keine Personen gefunden");

            }
            catch (Exception ex)
            {
                throw new Exception("Es wurden keine Personen gefunden", ex);
            }
            return results;
        }

        public PersonDAO? Read(int id)
        {
            PersonDAO result = null!;

            try
            {
                result = dbContext.Persons.FirstOrDefault(p => p.Id == id);
                if (null == result)
                {
                    throw new Exception($"Es wurde keine Person mit der Id {id} gefunden");
                }
            } catch(Exception ex) {
                throw new Exception($"Es wurde keine Person mit der Id {id} gefunden");
            }

            return result;
        }

        public PersonDAO Update(PersonDAO model)
        {
            try
            {
                dbContext.Persons.Update(model);
            }
            catch (Exception ex)
            {
                throw new Exception("Person konnte nicht aktualisiert werden", ex);
            }

            return model;
        }

        public List<PersonDAO>? findByFirstName(string name)
        {
            var results = dbContext.Persons.Where(p => p.FirstName == name).ToList();
            if (results.IsNullOrEmpty())
            {
                throw new Exception($"Es wurde keine Person mit dem Vornamen {name} gefunden");
            }
            return results;
        }
        public List<PersonDAO>? findByName(string name)
        {
            var results = dbContext.Persons.Where(p => p.Name == name).ToList();
            if (results.IsNullOrEmpty())
            {
                throw new Exception($"Es wurde keine Person mit dem Nachnamen {name} gefunden");
            }
            return results;
        }

        public List<PersonDAO> findByFirstNameAndName(string firstNname, string name)
        {
            var results = dbContext.Persons.Where(p => p.FirstName == firstNname && p.Name == name).ToList();
            if (results.IsNullOrEmpty()) return new();
            return results;
        }

        List<PersonDAO> IPersonService.findByFirstNameAndName(string firstNname, string name)
        {
            throw new NotImplementedException();
        }
    }
}