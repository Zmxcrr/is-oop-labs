using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class RegularMagneticTrack : IRouteSection
{
    private readonly double? _length;

    public RegularMagneticTrack(double? length)
    {
        _length = length > 0 ? length : null;
    }

    public TravelResult Travel(Train train)
    {
        if (_length is null) return new TravelResult.Failure("Invalid length");
        return train.CalculateTravelTime(_length.Value);
    }
}