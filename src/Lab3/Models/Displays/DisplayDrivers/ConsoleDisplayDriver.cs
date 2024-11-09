using System.Drawing;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;

public class ConsoleDisplayDriver : IDisplayDriver
{
    private Color _currentColor;

    public ConsoleDisplayDriver(Color color)
    {
        _currentColor = color;
    }

    public void SetColor(Color color)
    {
        _currentColor = color;
    }

    public void ClearOutput() => Console.Clear();

    public virtual void Write(string text)
    {
        Console.WriteLine(Crayon.Output.Rgb(_currentColor.R, _currentColor.G, _currentColor.B).Text(text));
    }
}