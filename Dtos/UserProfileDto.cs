using System.ComponentModel.DataAnnotations;

namespace FlashcardBackend.Dtos;

public class UserProfileDto
{
    [Required]
    public string Name {get; set;}
    [Required]
    [EmailAddress]
    public string Email {get; set;}

    public UserProfileDto(){
        if(Name == null)
        {
            Name = "";
        }
        
        if(Email == null)
        {
            Email = "";
        }
    }
}