using System.Drawing;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;

public interface IDisplayDriver
{
    void SetColor(Color color);

    void ClearOutput();

    void Write(string text);
}