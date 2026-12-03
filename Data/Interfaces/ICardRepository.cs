using System.Security.Claims;
using FlashcardBackend.Dtos;
using FlashcardBackend.Models;

namespace FlashcardBackend.Data.Interfaces;

public interface ICardRepository
{
    public Task<IEnumerable<Card>> GetCards(ClaimsPrincipal user);
    public Task<Card?> AddCard(ClaimsPrincipal user, CardContentDto cardContent);
    public Task<bool> EditCard(ClaimsPrincipal user, CardContentDto cardContent, int cardId);
    public Task<bool> DeleteCard(ClaimsPrincipal user, int cardId);
    public Task<IEnumerable<Card>> GetStudyCards(ClaimsPrincipal user);
    public Task<bool> BulkDelete(ClaimsPrincipal user, int[] cardIds);
    public Task<bool> BulkUpdate(ClaimsPrincipal user, IReadOnlyList<StudyUpdateDto> updates);
    public List<StudyUpdateDto> ScheduleLapsedCards(int[] cardIds);
    public List<StudyUpdateDto> ScheduleCards(IEnumerable<StudyUpdateDto> cardData);
}