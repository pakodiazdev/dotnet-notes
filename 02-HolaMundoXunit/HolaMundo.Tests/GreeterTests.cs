using HolaMundo;
using Xunit;

namespace HolaMundo.Tests;

public class GreeterTests
{
    [Fact]
    public void GetMessage_ReturnsHelloWorld()
    {
        string actual = Greeter.GetMessage();

        Assert.Equal("Hola, mundo", actual);
    }
}