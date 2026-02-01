namespace SizzlingHotProductsMVC.Tests;

public class SizzlingHotServiceTests
{
    [Fact]
    public void GetResults_ShouldReturnExpectedTopProductFor19July()
    {
        // Arrange
        var service = new SizzlingHotService();

        // Act
        var results = service.GetResults();

        // Assert
        Assert.Equal(
             "Ezy Storage 37L Flexi Laundry Basket - White",
            results["19/07/2021"]
        );
    }

    [Fact]
    public void GetResults_ShouldReturnTopProductForThreeDayPeriod()
    {
        var service = new SizzlingHotService();
        var results = service.GetResults();

        Assert.Equal(
             "Ezy Storage 37L Flexi Laundry Basket - White",
            results["19/07/2021 - 21/07/2021"]
        );
    }
}