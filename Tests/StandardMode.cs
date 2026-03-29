using CalculatorTest.Handlers;

namespace CalculatorTest.Tests;

public class StandardMode
{
    private MainWindowHandler mainWindow;
    private StandardViewHandler standardView;

    [OneTimeSetUp]
    public void Setup()
    {
        mainWindow = new MainWindowHandler();
        mainWindow.LaunchCalculator();
        standardView = new StandardViewHandler(mainWindow.Window);

        mainWindow.SelectCalculatorMode(MainWindowHandler.Modes.Standard);
    }

    [Test]
    public void TC01_ClearResult()
    {
        Console.WriteLine("STEP 1: Enter any number.");
        standardView.PressNumber2();

        Assert.That(standardView.GetResult().Equals("2"));

        Console.WriteLine("STEP 2: Clear calculation result.");
        standardView.ClearCalculations();

        Assert.That(standardView.GetResult().Equals("0"));
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        if (!mainWindow.Application.HasExited)
        { mainWindow.CloseCalculator(); }
    }
}
