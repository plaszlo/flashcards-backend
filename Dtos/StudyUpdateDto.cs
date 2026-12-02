namespace FlashcardBackend.Dtos;

public class StudyUpdateDto
{
    public int CardId { get; set; }
    public int Repetition { get; set; }
    public DateOnly? LastReview { get; set; }
    public DateOnly? NextReview { get; set; }
}