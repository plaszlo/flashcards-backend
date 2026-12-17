using System.Security.Claims;
using Dapper;
using FlashcardBackend.Data.Interfaces;
using FlashcardBackend.Dtos;
using FlashcardBackend.Models;

namespace FlashcardBackend.Data.Repositories;

public class CardRepository : ICardRepository
{
    private readonly DataContextDapper _dapper;

    public CardRepository(IConfiguration config)
    {
        _dapper = new DataContextDapper(config);
    }

    public async Task<IEnumerable<Card>> GetCards(ClaimsPrincipal user)
    {
        int userId = GetUserId(user);

        string sql = "SELECT * FROM Cards WHERE UserId = @UserId";

        return await _dapper.LoadDataAsync<Card>(sql, new {userId});
    }

    public async Task<Card?> AddCard(ClaimsPrincipal user, CardContentDto cardContent)
    {
        int userId = GetUserId(user);

        DateOnly nextReview = DateOnly.FromDateTime(DateTime.Today).AddDays(Random.Shared.Next(2, 4));

        string sql = @"
            INSERT INTO Cards (
                UserId, Term, Definition, NextReview
            ) 
            OUTPUT INSERTED.*
            VALUES (
                @UserId, @Term, @Definition, @NextReview
            )
        ";

        var sqlParams = new DynamicParameters();
        sqlParams.Add("@UserId", userId);
        sqlParams.Add("@Term", cardContent.Term);
        sqlParams.Add("@Definition", cardContent.Definition);
        sqlParams.Add("@NextReview", nextReview);

        return await _dapper.LoadDataSingleAsync<Card>(sql, sqlParams);
    }

    public async Task<bool> EditCard(ClaimsPrincipal user, CardContentDto cardContent, int cardId)
    {
        int userId = GetUserId(user);

        string sql = @"
            UPDATE Cards
            SET Term = @Term,
                Definition = @Definition
            WHERE CardId = @CardId AND UserId = @UserId
        ";

        var sqlParams = new DynamicParameters();
        sqlParams.Add("@UserId", userId);
        sqlParams.Add("@Term", cardContent.Term);
        sqlParams.Add("@Definition", cardContent.Definition);
        sqlParams.Add("@CardId", cardId);

        return await _dapper.ExecuteSqlAsync(sql, sqlParams);
    }

    public async Task<bool> DeleteCard(ClaimsPrincipal user, int cardId)
    {
        int userId = GetUserId(user);

        string sql = "DELETE FROM Cards WHERE CardId = @CardId AND UserId = @UserId";

        var sqlParams = new DynamicParameters();
        sqlParams.Add("@CardId", cardId);
        sqlParams.Add("@UserId", userId);

        return await _dapper.ExecuteSqlAsync(sql, sqlParams);
    }

    public async Task<bool> BulkDelete(ClaimsPrincipal user, int[] cardIds)
    {
        int userId = GetUserId(user);

        string sql = @"
            DELETE FROM Cards 
            WHERE CardId IN @CardIds
                AND UserId = @UserId";
            
        var sqlParams = new DynamicParameters();
        sqlParams.Add("@UserId", userId);  
        sqlParams.Add("@CardIds", cardIds);

        return await _dapper.ExecuteSqlAsync(sql, sqlParams);
    }

    public async Task<bool> ResetDemoCards()
    {
        string sql = @"
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;

            DECLARE @Today DATE = CAST(GETDATE() AS DATE);
            DECLARE @UserId INT = 1;

            DELETE FROM dbo.Cards
            WHERE UserId = @UserId;

            INSERT INTO dbo.Cards (UserId, Term, Definition, Repetition, LastReview, NextReview)
            VALUES
                (@UserId, N'frantic',      N'being wild, emotionally out of control, or extremely worried, frightened, or upset', 0, NULL, DATEADD(DAY, -1, @Today)),
                (@UserId, N'swivel',       N'a mechanism that lets an attached object turn or rotate freely around a central point, axis, or pivot', 0, NULL, DATEADD(DAY, -1, @Today)),
                (@UserId, N'skirt around', N'1. physical - to go around the edge or border of something 2. figurative - to avoid a topic, issue, or rule', 0, NULL, @Today),
                (@UserId, N'paradox',      N'a statement, situation, or person that appears self-contradictory or absurd on the surface, yet may reveal a deeper truth or expose a genuine logical problem', 0, DATEADD(DAY, -1, @Today), NULL),
                (@UserId, N'rampant',      N'spreading quickly, widely, and in an uncontrolled way', 1, DATEADD(DAY, -3, @Today), DATEADD(DAY, 5, @Today)),
                (@UserId, N'disarray',     N'a state of disorder, confusion, lack of organization, or untidiness', 1, DATEADD(DAY, -2, @Today), DATEADD(DAY, 6, @Today)),
                (@UserId, N'gravel',       N'a collection of small, loose stones or rock fragments that are larger than grains of sand', 1, DATEADD(DAY, -3, @Today), DATEADD(DAY, 2, @Today)),
                (@UserId, N'onerous',      N'difficult to do, burdensome, or causing great hardship and effort', 1, DATEADD(DAY, -2, @Today), DATEADD(DAY, 3, @Today)),
                (@UserId, N'maroon',       N'a dark, rich shade that is typically a deep reddish-brown or dark brownish-purple', 2, DATEADD(DAY, -6, @Today), DATEADD(DAY, 15, @Today)),
                (@UserId, N'seraph',       N'a celestial being in Jewish, Christian and Islamic traditions, often associated with fire and light', 2, DATEADD(DAY, -5, @Today), DATEADD(DAY, 18, @Today)),
                (@UserId, N'garrison',     N'a body of troops stationed in a specific location - such as a fort, castle, city, or ship - to guard and defend it, or the military installation and buildings where those troops live', 2, DATEADD(DAY, -6, @Today), DATEADD(DAY, 7, @Today)),
                (@UserId, N'verbosity',    N'the quality or state of using more words than necessary to express an idea', 7, DATEADD(DAY, -405, @Today), @Today);

            COMMIT TRANSACTION;";

        return await _dapper.ExecuteSqlAsync(sql);
    }

    private static int GetUserId(ClaimsPrincipal user)
    {
        string? claimValue = user.FindFirst("userId")?.Value;
        int.TryParse(claimValue, out int userId);
        return userId;
    }
}