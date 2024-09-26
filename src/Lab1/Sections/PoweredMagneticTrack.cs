using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class PoweredMagneticTrack : IRouteSection
{
    private readonly double? _length;

    private readonly double? _force;

    public PoweredMagneticTrack(double? length, double? force)
    {
        _length = length > 0 ? length : null;
        _force = force;
    }

    public TravelResult Travel(Train train)
    {
        if (_length is null || _force is null) return new TravelResult.Failure("Invalid argument");
        if (!train.ApplyForce(_force.Value)) return new TravelResult.Failure("Force applied to train more than maximum force");
        return train.CalculateTravelTime(_length.Value);
    }
}