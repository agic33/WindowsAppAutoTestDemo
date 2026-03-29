using CalculatorTest.Repository;
using FlaUI.Core.AutomationElements;
using System.Text.RegularExpressions;

namespace CalculatorTest.Handlers
{
    public class StandardViewHandler
    {
        public Window MainWindow { get; private set; }
        public StandardWindow PageObjects { get; private set; }

        public StandardViewHandler(Window window)
        {
            MainWindow = window;
            PageObjects = new StandardWindow(MainWindow);
        }

        public string GetResult()
        {
            var value = PageObjects.Result.Properties.Name;
            return Regex.Replace(value, "[^0-9]", String.Empty);
        }

        public void PressNumber2()
        {
            PageObjects.Button2.Invoke();

            Console.WriteLine("Number 2 entered.");
        }

        public void ClearCalculations()
        {
            PageObjects.ButtonClear.Invoke();

            Console.WriteLine("Calculation result has been cleaned.");
        }
    }
}
