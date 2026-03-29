using CalculatorTest.Handlers;

namespace CalculatorTest.Tests;

public class LaunchAndClose
{
    private MainWindowHandler mainWindow;


    [SetUp]
    public void Setup()
    {
        mainWindow = new MainWindowHandler();

    }

    [Test]
    public void TC01_LaunchandCloseApplication()
    {
        Console.WriteLine("STEP 1: Launch the calculator.");
        mainWindow.LaunchCalculator();

        Assert.That(mainWindow.Window, Is.Not.Null);

        Console.WriteLine("STEP 2: Close the calculator.");
        mainWindow.CloseCalculator();

        Assert.That(mainWindow.Application.HasExited);
    }

    [Test]
    public void TC02_SelectDifferentViews()
    {
        Console.WriteLine("STEP 1: Launch the calculator.");
        mainWindow.LaunchCalculator();

        Console.WriteLine("STEP 2: Selecting Scientific mode.");
        mainWindow.SelectCalculatorMode(MainWindowHandler.Modes.Scientific, byClick: true);

        Assert.That(mainWindow.GetActiveMode().Equals("Scientific"));

        Console.WriteLine("STEP 3: Selecting Programmer mode.");
        mainWindow.SelectCalculatorMode(MainWindowHandler.Modes.Programmer, byClick: true);

        Assert.That(mainWindow.GetActiveMode().Equals("Programmer"));

        Console.WriteLine("STEP 4: Selecting Standard mode.");
        mainWindow.SelectCalculatorMode(MainWindowHandler.Modes.Standard, byClick: true);

        Assert.That(mainWindow.GetActiveMode().Equals("Standard"));
    }

    [TearDown]
    public void TearDown()
    {
        if(!mainWindow.Application.HasExited)
        {  mainWindow.CloseCalculator(); }
    }
}
