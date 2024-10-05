using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class RegularMagneticTrack : IRouteSection
{
    private readonly Length _length;

    public RegularMagneticTrack(Length length)
    {
        _length = length;
    }

    public SectionResult Travel(Train train)
    {
        return train.CalculateTravelTime(_length.Value);
    }
}