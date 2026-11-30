using AwesomeAssertions;
using TronderLeikan.Domain.Games;

namespace TronderLeikan.Domain.Tests.Games;

public class SimracingResultTests
{
    [Fact]
    public void Register_SetsAlleVerdier()
    {
        var gameId = Guid.NewGuid();
        var personId = Guid.NewGuid();

        var result = SimracingResult.Register(gameId, personId, raceTimeMs: 92_543);

        result.Id.Should().NotBeEmpty();
        result.GameId.Should().Be(gameId);
        result.PersonId.Should().Be(personId);
        result.RaceTimeMs.Should().Be(92_543);
    }

}
