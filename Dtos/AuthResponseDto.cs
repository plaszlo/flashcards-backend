namespace FlashcardBackend.Dtos;

public class AuthResponseDto
{
    public UserProfileDto? UserData {get; set;}
    public string Token {get; set;}

    public AuthResponseDto()
    {
        if(Token == null)
        {
            Token = "";
        }
    }
}