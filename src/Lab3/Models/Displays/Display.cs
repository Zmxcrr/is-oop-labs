using Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Displays;

public class Display : IDisplay
{
    private readonly IDisplayDriver _driver;

    public Display(IDisplayDriver driver)
    {
        _driver = driver;
    }

    public void Print(string text)
    {
        _driver.ClearOutput();
        _driver.Write(text);
    }
}