using FlashcardBackend.Data.Interfaces;
using FlashcardBackend.Dtos;
using FlashcardBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlashcardBackend.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class CardController : ControllerBase
{
    private readonly ICardRepository _cardRepo;

    public CardController(ICardRepository cardRepo)
    {
        _cardRepo = cardRepo;
    }
    
    [HttpGet()]
    public async Task<IEnumerable<Card>> GetCards()
    {
        return await _cardRepo.GetCards(User);
    }

    [HttpPost()]
    public async Task<Card> AddCard(CardContentDto cardContent)
    {
        Card? newCard = await _cardRepo.AddCard(User, cardContent);

        if(newCard != null)
            return newCard;

        throw new Exception("Failed to add new card!");
    }

    [HttpPatch("{cardId}")]
    public async Task<IActionResult> UpdateCard(CardContentDto cardContent, int cardId)
    {
        if(await _cardRepo.EditCard(User, cardContent, cardId))
        {
            return NoContent();
        }

        throw new Exception("Failed to update card!");
    }

    [HttpDelete("{cardId}")]
    public async Task<IActionResult> DeleteCard(int cardId)
    {
        if(await _cardRepo.DeleteCard(User, cardId))
        {
            return NoContent();
        }

        throw new Exception("Failed to delete card!");
    }

    [HttpPost("BulkDelete")]
    public async Task<IActionResult> BulkDelete([FromBody] int[] cardIds)
    {
        if(await _cardRepo.BulkDelete(User, cardIds))
        {
            return NoContent();
        }

        throw new Exception("Failed to delete cards!");
    }
}