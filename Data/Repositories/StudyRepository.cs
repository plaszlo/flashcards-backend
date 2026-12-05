using System.Security.Claims;
using Dapper;
using FlashcardBackend.Data.Interfaces;
using FlashcardBackend.Dtos;
using System.Text.Json;

namespace FlashcardBackend.Data.Repositories;

public class StudyRepository : IStudyRepository
{
    private readonly DataContextDapper _dapper;

    public StudyRepository(IConfiguration config)
    {
        _dapper = new DataContextDapper(config);
    }

    public async Task<bool> BulkUpdate(ClaimsPrincipal user, IReadOnlyList<StudyUpdateDto> updates)
    {
        int userId = GetUserId(user);
        string updatesJson = JsonSerializer.Serialize(updates);

        string sql = @"
            UPDATE c
            SET Repetition = j.Repetition,
                LastReview = j.LastReview,
                NextReview = j.NextReview
            FROM Cards c
            INNER JOIN OPENJSON(@UpdatesJson)
            WITH
            (
                CardId INT,
                Repetition INT,
                LastReview DATE,
                NextReview DATE
            ) j
                ON c.CardId = j.CardId
            WHERE c.UserId = @UserId;";

        var sqlParams = new DynamicParameters();
        sqlParams.Add("@UserId", userId);
        sqlParams.Add("@UpdatesJson", updatesJson);

        return await _dapper.ExecuteSqlAsync(sql, sqlParams);
    }

    public List<StudyUpdateDto> RescheduleCards(int[] cardIds)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

        return cardIds
            .Select((cardId, index) => new StudyUpdateDto
            {
                CardId = cardId,
                Repetition = 0,
                LastReview = null,
                NextReview = today.AddDays(index / 5)
            }).ToList();
    }

    public List<StudyUpdateDto> ScheduleCards(IEnumerable<StudyUpdateDto> cardData)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        var repMultipliers = new Dictionary<int, float>
        {
            { 1, 3.0f },
            { 2, 2.6f },
            { 3, 2.3f },
            { 4, 2.1f },
            { 5, 2.0f },
            { 6, 1.9f }
        };

        return cardData
            .Select(card =>
            {
                if (card.Repetition == 0)
                {
                    Random rng = new Random();

                    return new StudyUpdateDto
                    {
                        CardId = card.CardId,
                        Repetition = card.Repetition + 1,
                        LastReview = today,
                        NextReview = today.AddDays(rng.Next(5, 7))
                    };
                }

                if (card.Repetition == 7)
                {
                    return new StudyUpdateDto
                    {
                        CardId = card.CardId,
                        Repetition = card.Repetition + 1,
                        LastReview = today,
                        NextReview = null
                    };
                }

                int interval = today.DayNumber - (card.LastReview ?? today).DayNumber;
                
                float multiplier = repMultipliers.GetValueOrDefault(card.Repetition, 1.9f);
                
                int newInterval = (int)Math.Round(interval * multiplier);

                return new StudyUpdateDto
                {
                    CardId = card.CardId,
                    Repetition = card.Repetition + 1,
                    LastReview = today,
                    NextReview = today.AddDays(newInterval)
                };
            }).ToList();
    }


    private static int GetUserId(ClaimsPrincipal user)
    {
        string? claimValue = user.FindFirst("userId")?.Value;
        int.TryParse(claimValue, out int userId);
        return userId;
    }
}