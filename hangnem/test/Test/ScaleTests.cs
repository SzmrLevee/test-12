using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Test
{
    public class Tests
    {
        private ChromeDriver? _webDriver;
        private readonly string[] _notes = ["C", "D", "E", "F", "G", "A", "H"];

        [SetUp]
        public void SetUp()
        {
            var chromeOptions = new ChromeOptions();
            _webDriver = new ChromeDriver(chromeOptions);
        }

        [TearDown]
        public void TearDown()
        {
            _webDriver?.Quit();
            _webDriver?.Dispose();
        }

        [TestCase("C", new[] { "C", "E", "G" })]
        [TestCase("D", new[] { "D", "F", "A" })]
        [TestCase("E", new[] { "E", "G", "H" })]
        [TestCase("F", new[] { "F", "A", "C" })]
        [TestCase("G", new[] { "G", "H", "D" })]
        [TestCase("A", new[] { "A", "C", "E" })]
        [TestCase("H", new[] { "H", "D", "F" })]
        public void CorrectNotesAreHighlightedAccordingToScale(string selectedNote,
            string[] expectedHighlighted)
        {
            if (_webDriver == null) throw new Exception("WebDriver is null");

            _webDriver.Url = "http://localhost:3000";
            _webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            var dropdown = _webDriver.FindElement(By.Id("note"));
            var selectElement = new OpenQA.Selenium.Support.UI.SelectElement(dropdown);
            selectElement.SelectByValue(selectedNote);

            Thread.Sleep(1000);
            
            foreach (string note in _notes)
            {
                var noteElement = _webDriver.FindElement(By.Id(note));
                string classes = noteElement.GetAttribute("class") ?? "";

                if (expectedHighlighted.Contains(note))
                {
                    Assert.That(classes.Contains("bg-black"),
                        $"{note} should be highlighted, but wasn't.");
                }
                else
                {
                    Assert.That(classes.Contains("bg-white"),
                        $"{note} should NOT be highlighted, but was.");
                }
            }
        }
    }
}
