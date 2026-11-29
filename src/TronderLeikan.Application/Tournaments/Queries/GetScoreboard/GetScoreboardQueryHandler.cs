using Microsoft.EntityFrameworkCore;
using TronderLeikan.Application.Common.Errors;
using TronderLeikan.Application.Common.Interfaces;
using TronderLeikan.Application.Common.Results;
using TronderLeikan.Application.Tournaments.Responses;
using TronderLeikan.Domain.Tournaments;

namespace TronderLeikan.Application.Tournaments.Queries.GetScoreboard;

public sealed class GetScoreboardQueryHandler(IAppDbContext db)
    : IQueryHandler<GetScoreboardQuery, ScoreboardEntryResponse[]>
{
    public async Task<Result<ScoreboardEntryResponse[]>> Handle(GetScoreboardQuery query, CancellationToken ct = default)
    {
        var tournament = await db.Tournaments.FindAsync([query.TournamentId], ct);
        if (tournament is null)
            return TournamentErrors.NotFound;

        var rules = tournament.PointRules;

        // Hent alle fullførte spill i turneringen
        var games = await db.Games
            .Where(g => g.TournamentId == query.TournamentId && g.IsDone)
            .ToListAsync(ct);

        var allPersonIds = games.SelectMany(g =>
            g.Participants.Concat(g.Organizers).Concat(g.Spectators)).Distinct().ToList();

        var persons = await db.Persons
            .Where(p => allPersonIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        var points = PointCalculator.Calculate(games, rules);

        // Sorter synkende og beregn rank med ties, bare over personene som vises
        var sorted = points.Values
            .Where(p => persons.ContainsKey(p.PersonId))
            .OrderByDescending(p => p.Total)
            .ToList();
        var entries = new List<ScoreboardEntryResponse>();
        var rank = 1;
        for (var i = 0; i < sorted.Count; i++)
        {
            if (i > 0 && sorted[i].Total < sorted[i - 1].Total)
                rank = i + 1;
            var person = persons[sorted[i].PersonId];
            entries.Add(new ScoreboardEntryResponse(person.Id, person.FirstName, person.LastName, sorted[i].Total, rank));
        }

        return entries.ToArray();
    }
}
