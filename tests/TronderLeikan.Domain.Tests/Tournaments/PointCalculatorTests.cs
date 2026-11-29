using AwesomeAssertions;
using TronderLeikan.Domain.Games;
using TronderLeikan.Domain.Tournaments;

namespace TronderLeikan.Domain.Tests.Tournaments;

public class PointCalculatorTests
{
    private static readonly TournamentPointRules Rules = TournamentPointRules.Default();

    private static int Total(IReadOnlyDictionary<Guid, PersonPoints> points, Guid personId) =>
        points.TryGetValue(personId, out var p) ? p.Total : 0;

    [Fact]
    public void Calculate_Deltaker_FarDeltakerpoeng()
    {
        var person = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddParticipant(person);
        game.Complete([], [], []);

        var points = PointCalculator.Calculate([game], Rules);

        Total(points, person).Should().Be(3);
    }

    [Fact]
    public void Calculate_Plassering_ErAdditivOppaaDeltakerpoeng()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var c = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddParticipant(a);
        game.AddParticipant(b);
        game.AddParticipant(c);
        game.Complete([a], [b], [c]);

        var points = PointCalculator.Calculate([game], Rules);

        Total(points, a).Should().Be(3 + 3);
        Total(points, b).Should().Be(3 + 2);
        Total(points, c).Should().Be(3 + 1);
    }

    [Fact]
    public void Calculate_ArrangorUtenDeltakelse_FarBareArrangorpoeng()
    {
        var person = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddOrganizer(person, withParticipation: false);
        game.Complete([], [], []);

        var points = PointCalculator.Calculate([game], Rules);

        Total(points, person).Should().Be(3);
    }

    [Fact]
    public void Calculate_ArrangorMedDeltakelse_FarArrangorOgDeltakerpoeng()
    {
        var person = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddOrganizer(person, withParticipation: true);
        game.Complete([], [], []);

        var points = PointCalculator.Calculate([game], Rules);

        Total(points, person).Should().Be(1 + 3);
    }

    [Fact]
    public void Calculate_FlaggetForArrangorDeltakelse_GjelderHeleSpillet()
    {
        var medDeltakelse = Guid.NewGuid();
        var utenDeltakelse = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddOrganizer(medDeltakelse, withParticipation: true);
        game.AddOrganizer(utenDeltakelse, withParticipation: false);
        game.Complete([], [], []);

        var points = PointCalculator.Calculate([game], Rules);

        // Flagget settes for spillet, så begge arrangørene regnes med deltakelse
        Total(points, medDeltakelse).Should().Be(1 + 3);
        Total(points, utenDeltakelse).Should().Be(1 + 3);
    }

    [Fact]
    public void Calculate_ArrangorSomOgsaaErDeltaker_FarDeltakerpoengToGanger()
    {
        // Kjent forhold: personen står i både Participants og Organizers
        var person = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddParticipant(person);
        game.AddOrganizer(person, withParticipation: true);
        game.Complete([], [], []);

        var points = PointCalculator.Calculate([game], Rules);

        Total(points, person).Should().Be(3 + 1 + 3);
    }

    [Fact]
    public void Calculate_Tilskuer_FarTilskuerpoeng()
    {
        var person = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddSpectator(person);
        game.Complete([], [], []);

        var points = PointCalculator.Calculate([game], Rules);

        Total(points, person).Should().Be(1);
    }

    [Fact]
    public void Calculate_DeltPlassering_GirFullePoengTilAlle()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddParticipant(a);
        game.AddParticipant(b);
        game.Complete([a, b], [], []);

        var points = PointCalculator.Calculate([game], Rules);

        Total(points, a).Should().Be(3 + 3);
        Total(points, b).Should().Be(3 + 3);
    }

    [Fact]
    public void Calculate_UfullfortSpill_Ignoreres()
    {
        var person = Guid.NewGuid();
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddParticipant(person);

        var points = PointCalculator.Calculate([game], Rules);

        points.Should().BeEmpty();
    }

    [Fact]
    public void Calculate_FlereSpill_SummererOgFordelerPerSpillOgRolle()
    {
        var person = Guid.NewGuid();
        var spill1 = Game.Create("Spill 1", Guid.NewGuid());
        spill1.AddParticipant(person);
        spill1.Complete([person], [], []);
        var spill2 = Game.Create("Spill 2", Guid.NewGuid());
        spill2.AddSpectator(person);
        spill2.Complete([], [], []);

        var points = PointCalculator.Calculate([spill1, spill2], Rules);

        points[person].Total.Should().Be(3 + 3 + 1);
        points[person].Entries.Should().BeEquivalentTo(new[]
        {
            new PointEntry(spill1.Id, PointRole.Participant, 3),
            new PointEntry(spill1.Id, PointRole.FirstPlace, 3),
            new PointEntry(spill2.Id, PointRole.Spectator, 1)
        });
    }

    [Fact]
    public void Calculate_EgendefinerteRegler_BrukesIStedetForStandard()
    {
        var person = Guid.NewGuid();
        var rules = TournamentPointRules.Custom(5, 4, 3, 2, 1, 6, 7);
        var game = Game.Create("Spill", Guid.NewGuid());
        game.AddParticipant(person);
        game.Complete([person], [], []);

        var points = PointCalculator.Calculate([game], rules);

        Total(points, person).Should().Be(5 + 4);
    }
}
