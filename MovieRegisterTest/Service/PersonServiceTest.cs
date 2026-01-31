using Microsoft.IdentityModel.Tokens;
using MovieDAOLibrary.Util;
using MovieLibrary.Model.DataAccessLayer;
using MovieRegister.Configuration;
using MovieRegister.Service;
using Xunit.Abstractions;

namespace PersonRegisterTest
{


    public class PersonServiceTest
    {
        private readonly ITestOutputHelper output;
        private PersonService service = null!;
        private bool run = false;

        private static int count = 0;
        private static List<PersonDAO> results = null!;

        public PersonServiceTest(ITestOutputHelper output)
        {
            this.output = output;
            service = new PersonService(new MovieRegisterContext());
        }

        [Fact]
        public void TestCreate() 
        {
            if (run) return;

            Assert.NotNull(service);
            var list = DbSetupUtil.GetInstance().GetStaff();
            Assert.True(list.Count > 0);

            list.ForEach(s =>
            {
                try
                {
                    var model = s.Director;
                    if(null != model)
                    {
                        model = service.Create(model);
                        Assert.NotNull(model);
                    }

                    model = s.Cut;
                    if (null != model)
                    {
                        model = service.Create(model);
                        Assert.NotNull(model);
                    }

                    model = s.CoDirector;
                    if (null != model)
                    {
                        model = service.Create(model);
                        Assert.NotNull(model);
                    }

                    model = s.Camera;
                    if (null != model)
                    {
                        model = service.Create(model);
                        Assert.NotNull(model);
                    }

                    model = s.Production;
                    if (null != model)
                    {
                        model = service.Create(model);
                        Assert.NotNull(model);
                    }

                    model = s.Music;
                    if (null != model)
                    {
                        model = service.Create(model);
                        Assert.NotNull(model);
                    }

                    model = s.Script;
                    if (null != model)
                    {
                        model = service.Create(model);
                        Assert.NotNull(model);
                    }
                }
                catch (Exception ex)
                {
                    output.WriteLine($"Fehler bei {s}: {ex.Message}");
                }
            });
            run = true;
        }

        [Fact]
        public void TestRead()
        {
            if (!run) TestCreate();
            results = service.Read();
            Assert.NotNull(results);
            Assert.True(results!.Count > 0);
            count = results!.Count;
            output.WriteLine($"{results.Count} Personen gefunden");
        }

        [Fact]
        public void TestReadById()
        {
            if (!run) TestCreate();

            for (int id = 1; id <= count; id++)
            {
                var result = service.Read(id);
                Assert.NotNull(result);
                Assert.Equal(id, result.Id);
            }
        }

        [Fact]
        public void TestFindByFirstName()
        {
            if (!run) TestCreate();
            if(results.IsNullOrEmpty()) TestRead();

            results.ForEach(r =>
            {
                var list = service.findByFirstName(r.FirstName);
                Assert.NotNull(list);
                Assert.True(list.Count > 0);
            });
        }

        [Fact]
        public void TestFindByName()
        {
            if (!run) TestCreate();
            if(results.IsNullOrEmpty()) TestRead();

            results.ForEach(r =>
            {
                var list = service.findByName(r.Name);
                Assert.NotNull(list);
                Assert.True(list.Count > 0);
            });
        }

        [Fact]
        public void TestFindByFirstNameAndName()
        {
            if (!run) TestCreate();
            if(results.IsNullOrEmpty()) TestRead();

            results.ForEach(r =>
            {
                var list = service.findByFirstNameAndName(r.FirstName, r.Name);
                Assert.NotNull(list);
                Assert.True(list.Count > 0);
            });
        }
    }
}