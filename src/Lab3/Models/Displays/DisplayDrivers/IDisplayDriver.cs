namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;

public interface IDisplayDriver
{
    void ClearOutput();

    void Write(string text);
}