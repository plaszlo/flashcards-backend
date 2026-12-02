namespace FlashcardBackend.Dtos;

public class StudyResetDto
{
    public int CardId { get; set; }
    public DateOnly? NextReview { get; set; }
}