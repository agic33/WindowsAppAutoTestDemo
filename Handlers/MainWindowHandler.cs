using CalculatorTest.Repository;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Tools;
using FlaUI.UIA3;

namespace CalculatorTest.Handlers
{
    public class MainWindowHandler
    {
        public Application Application { get; private set; }
        public UIA3Automation Automation { get; private set; }
        public Window Window { get; private set; }

        public CalculatorMainWindow PageObjects {  get; private set; }

        public enum Modes
        {
            Standard,
            Scientific,
            Graphing,
            Programmer,
            Date,
            Currency,
            Volume,
            Length,
            Weight,
            Temperature
        };

        public void LaunchCalculator()
        {
            Automation = new UIA3Automation();
           
            string appId = "Microsoft.WindowsCalculator_8wekyb3d8bbwe!App";
            Application = Application.LaunchStoreApp(appId);

            Window = Retry.WhileNull(() =>
                    Application.GetMainWindow(Automation),
                    TimeSpan.FromSeconds(10)
            ).Result;

            Console.WriteLine($"Window opened: {Window.Title}");

            PageObjects = new CalculatorMainWindow(Window);
        }

        public void CloseCalculator()
        {
            Console.WriteLine("Closing Calculator application.");
            Application.Kill();
            if (Application.HasExited)
            { 
                Console.WriteLine($"Calculator closed."); 
            }
            else
            {
                Console.WriteLine("Failed to close Calculator application.");
            }
        }

        public string GetActiveMode()
        {
            return PageObjects.Header.Text;
        }

        public void SelectCalculatorMode(Modes mode, bool byClick = false)
        {
            if (byClick)
            {
                PageObjects.ButtonNavigation.Click();
                switch (mode)
                {
                    case Modes.Standard: PageObjects.StandardMode.Click(); break;
                    case Modes.Scientific: PageObjects.ScientificMode.Click(); break;
                    case Modes.Programmer: PageObjects.ProgrammerMode.Click(); break;
                    default: Console.WriteLine($"Mode not yet implemented: {mode}"); break;
                }
            }
            else
            {
                PageObjects.ButtonNavigation.Invoke();
                switch (mode)
                {
                    case Modes.Standard: PageObjects.StandardMode.Select(); break;
                    case Modes.Scientific: PageObjects.ScientificMode.Select(); break;
                    case Modes.Programmer: PageObjects.ProgrammerMode.Select(); break;
                    default: Console.WriteLine($"Mode not yet implemented: {mode}"); break;
                }
            }

            Console.WriteLine($"Calculator mode selected: {GetActiveMode()}");
        }
    }
}
