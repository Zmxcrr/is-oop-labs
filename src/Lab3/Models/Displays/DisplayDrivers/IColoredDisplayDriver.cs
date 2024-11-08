using System.Drawing;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;

public interface IColoredDisplayDriver : IDisplayDriver
{
    Color FontColor { get; }

    void SetColor(Color color);
}