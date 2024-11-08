using System.Drawing;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;

public class ColoredConsoleDisplayDriver : ConsoleDisplayDriver, IColoredDisplayDriver
{
    public Color FontColor { get; private set; }

    public ColoredConsoleDisplayDriver()
    {
        FontColor = Color.Black;
    }

    public ColoredConsoleDisplayDriver(Color displayColor)
    {
        FontColor = displayColor;
    }

    public void SetColor(Color color)
    {
        FontColor = color;
    }

    public override void Write(string text)
    {
        Console.WriteLine(Crayon.Output
            .Rgb(FontColor.R, FontColor.G, FontColor.B)
            .Text(text));
    }
}