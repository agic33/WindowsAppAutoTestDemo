using FlaUI.Core.AutomationElements;


namespace CalculatorTest.Repository
{
    public class StandardWindow : CalculatorMainWindow
    {
        private readonly Window _window;

        public StandardWindow(Window window) : base (window)
        {
            _window = window;
        }

        //Elements on page
        public Button Button0 => FindElementbyId("num0Button").AsButton();
        public Button Button1 => FindElementbyId("num1Button").AsButton();
        public Button Button2 => FindElementbyId("num2Button").AsButton();
        public Button Button3 => FindElementbyId("num3Button").AsButton();
        public Button Button4 => FindElementbyId("num4Button").AsButton();
        public Button Button5 => FindElementbyId("num5Button").AsButton();
        public Button Button6 => FindElementbyId("num6Button").AsButton();
        public Button Button7 => FindElementbyId("num7Button").AsButton();
        public Button Button8 => FindElementbyId("num8Button").AsButton();
        public Button ButtonDivide => FindElementbyId("divideButton").AsButton();
        public Button ButtonMultiply => FindElementbyId("multiplyButton").AsButton();
        public Button ButtonMinus => FindElementbyId("minusButton").AsButton();
        public Button ButtonAdd => FindElementbyId("plusButton").AsButton();
        public Button ButtonEquals => FindElementbyId("equalButton").AsButton();
        public Button ButtonClear => FindElementbyId("clearButton").AsButton();
    }
}
