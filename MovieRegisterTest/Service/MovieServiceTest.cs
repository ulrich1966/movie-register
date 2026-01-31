using MovieDAOLibrary.Util;
using MovieRegister.Service;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace MovieRegisterTest;

public class MovieServiceTest
{


    private readonly ITestOutputHelper output;
    private MovieService service = null!;

    public MovieServiceTest(ITestOutputHelper output)
    {
        this.output = output;
        service = new MovieService();
        DbSetupUtil.GetInstance().SetUp();
    }
    [Fact]
    public void TestCreate()
    {
        Assert.NotNull(service);
        Assert.NotNull(service.StaffServ);
        output.WriteLine("{0}", "DONE!");
    }
}
