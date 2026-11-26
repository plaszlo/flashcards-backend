using FlashcardBackend.Models;

namespace FlashcardBackend.Dtos;

public class PracticeListsDto
{
    public List<Card> OverdueCards { get; set; } = [];
    public List<Card> TodaysCards { get; set; } = [];
    public List<Card> FutureCards { get; set; } = [];
    public List<Card> RecentlyReviewedCards { get; set; } = [];
}