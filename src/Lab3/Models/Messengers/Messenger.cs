using Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Messengers;

public class Messenger : IMessenger
{
    private readonly IDisplayDriver _driver;

    public Messenger(IDisplayDriver driver)
    {
        _driver = driver;
    }

    public void Print(string text)
    {
        _driver.Write($"[Messenger]: {text})");
    }
}