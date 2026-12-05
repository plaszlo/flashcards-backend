using System.Security.Claims;
using FlashcardBackend.Dtos;
using FlashcardBackend.Models;

namespace FlashcardBackend.Data.Interfaces;

public interface IStudyRepository
{
    public Task<bool> BulkUpdate(ClaimsPrincipal user, IReadOnlyList<StudyUpdateDto> updates);
    public List<StudyUpdateDto> RescheduleCards(int[] cardIds);
    public List<StudyUpdateDto> ScheduleCards(IEnumerable<StudyUpdateDto> cardData);
}