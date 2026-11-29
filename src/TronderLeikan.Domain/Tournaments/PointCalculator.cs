using TronderLeikan.Domain.Games;

namespace TronderLeikan.Domain.Tournaments;

// Hvilken rolle eller plassering et poeng kommer fra
public enum PointRole
{
    Participant,
    Organizer,
    Spectator,
    FirstPlace,
    SecondPlace,
    ThirdPlace
}

// Ett poengbidrag: hvilket spill, hvilken rolle og hvor mange poeng
public sealed record PointEntry(Guid GameId, PointRole Role, int Points);

// Samlet poengsum for en person med fordeling per spill og rolle
public sealed record PersonPoints(Guid PersonId, int Total, IReadOnlyList<PointEntry> Entries);

// Ren poengberegning: tar ferdige spill og poengregler, gir poeng per person
public static class PointCalculator
{
    public static IReadOnlyDictionary<Guid, PersonPoints> Calculate(
        IEnumerable<Game> games,
        TournamentPointRules rules)
    {
        var entries = new Dictionary<Guid, List<PointEntry>>();

        void Add(Guid personId, Guid gameId, PointRole role, int points)
        {
            if (!entries.TryGetValue(personId, out var list))
                entries[personId] = list = [];
            list.Add(new PointEntry(gameId, role, points));
        }

        foreach (var game in games.Where(g => g.IsDone))
        {
            // Deltakere får deltakerpoeng
            foreach (var personId in game.Participants)
                Add(personId, game.Id, PointRole.Participant, rules.Participation);

            // Arrangører - deltakelse avhenger av IsOrganizersParticipating, som gjelder hele spillet.
            // Står en person både som deltaker og som arrangør med deltakelse, får hun deltakerpoeng to ganger.
            foreach (var personId in game.Organizers)
            {
                if (game.IsOrganizersParticipating)
                {
                    Add(personId, game.Id, PointRole.Organizer, rules.OrganizedWithParticipation);
                    Add(personId, game.Id, PointRole.Participant, rules.Participation);
                }
                else
                {
                    Add(personId, game.Id, PointRole.Organizer, rules.OrganizedWithoutParticipation);
                }
            }

            // Tilskuere
            foreach (var personId in game.Spectators)
                Add(personId, game.Id, PointRole.Spectator, rules.Spectator);

            // Plasseringer er additive oppå deltakerpoeng, og delt plassering gir fulle poeng til alle
            foreach (var personId in game.FirstPlace)
                Add(personId, game.Id, PointRole.FirstPlace, rules.FirstPlace);
            foreach (var personId in game.SecondPlace)
                Add(personId, game.Id, PointRole.SecondPlace, rules.SecondPlace);
            foreach (var personId in game.ThirdPlace)
                Add(personId, game.Id, PointRole.ThirdPlace, rules.ThirdPlace);
        }

        return entries.ToDictionary(
            kv => kv.Key,
            kv => new PersonPoints(kv.Key, kv.Value.Sum(e => e.Points), kv.Value));
    }
}
