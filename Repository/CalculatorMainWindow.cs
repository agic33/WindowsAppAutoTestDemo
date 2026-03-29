using FlaUI.Core.AutomationElements;


namespace CalculatorTest.Repository
{
    public class CalculatorMainWindow
    {
        protected readonly Window _window;

        public CalculatorMainWindow(Window window)
        {
            _window = window;
        }

        

        //Elements on page
        
        public Button ButtonClose => FindElementbyId("Close").AsButton();
        public Button ButtonNavigation => FindElementbyId("TogglePaneButton").AsButton();
        public Button ButtonHistory => FindElementbyId("HistoryButton").AsButton();
        public TextBox Result => FindElementbyId("CalculatorResults").AsTextBox();
        public TextBox Header => FindElementbyId("Header").AsTextBox();

        public ListBoxItem StandardMode => FindElementbyId("Standard").AsListBoxItem();
        public ListBoxItem ScientificMode => FindElementbyId("Scientific").AsListBoxItem();
        public ListBoxItem ProgrammerMode => FindElementbyId("Programmer").AsListBoxItem();

        

        protected AutomationElement FindElementbyId(string text)
        {
            var element = _window.FindFirstDescendant(cf => cf.ByAutomationId(text));
            return element;
        }
    }
}
