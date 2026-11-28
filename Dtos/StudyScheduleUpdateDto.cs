namespace FlashcardBackend.Dtos;

public class StudyScheduleUpdateDto
{
    public int CardId { get; set; }
    public DateTime NextReview { get; set; }
}