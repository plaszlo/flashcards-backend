using FlashcardBackend.Data;
using FlashcardBackend.Data.Interfaces;
using FlashcardBackend.Data.Repositories;
using FlashcardBackend.Dtos;
using FlashcardBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlashcardBackend.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class StudyController : ControllerBase
{
    private readonly IStudyRepository _studyRepo;

    public StudyController(IStudyRepository studyRepo)
    {
        _studyRepo = studyRepo;
    }

    [HttpPatch("Reschedule")]
    public async Task<IActionResult> RescheduleCards([FromBody] int[] cardIds)
    {
        var updates = _studyRepo.RescheduleCards(cardIds);

        if (!await _studyRepo.BulkUpdate(User, updates))
        {
            return Problem(
                statusCode: 500,
                title: "Failed to update cards!");
        }

        return Ok(updates);
    }

    [HttpPatch("Schedule")]
    public async Task<IActionResult> ScheduleCards([FromBody] IEnumerable<StudyUpdateDto> cardData)
    {
        var updates = _studyRepo.ScheduleCards(cardData);

        if (!await _studyRepo.BulkUpdate(User, updates))
        {
            return Problem(
                statusCode: 500,
                title: "Failed to update cards!");
        }

        return Ok(updates);
    }
}