using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnswersController : ControllerBase
{
    // GET: api/answers
    [HttpGet]
    public IActionResult GetAllAnswers() => Ok("Список всех ответов");

    // GET: api/answers/5
    [HttpGet("{id}")]
    public IActionResult GetAnswerById(int id)
    {
        if (id == 1)
            return Ok("Ответ 1");
        return NotFound($"Ответ с ID {id} не найден");
    }

    // GET: api/answers/by-question/5
    [HttpGet("by-question/{questionId}")]
    public IActionResult GetAnswersByQuestionId(int questionId)
    {
        if (questionId == 1)
            return Ok($"Ответы для вопроса {questionId}");
        return NotFound($"Ответы для вопроса с ID {questionId} не найдены");
    }

    // GET: api/answers/correct/5
    [HttpGet("correct/{questionId}")]
    public IActionResult GetCorrectAnswerByQuestionId(int questionId)
    {
        if (questionId == 1)
            return Ok($"Правильный ответ для вопроса {questionId}");
        return NotFound($"Правильный ответ для вопроса с ID {questionId} не найден");
    }

    // POST: api/answers
    [HttpPost]
    public IActionResult CreateAnswer()
    {
        // В реальном приложении здесь будет логика создания ответа
        return Created("/api/answers/1", "Ответ создан");
    }

    // POST: api/answers/for-question/5
    [HttpPost("for-question/{questionId}")]
    public IActionResult CreateAnswerForQuestion(int questionId)
    {
        // В реальном приложении здесь будет логика создания ответа для конкретного вопроса
        return Created($"/api/answers/1", $"Ответ для вопроса {questionId} создан");
    }

    // PUT: api/answers/5
    [HttpPut("{id}")]
    public IActionResult UpdateAnswer(int id)
    {
        if (id == 1)
            return NoContent();
        return NotFound($"Ответ с ID {id} не найден");
    }

    // PATCH: api/answers/5/mark-correct
    [HttpPatch("{id}/mark-correct")]
    public IActionResult MarkAnswerAsCorrect(int id)
    {
        if (id == 1)
            return Ok($"Ответ {id} отмечен как правильный");
        return NotFound($"Ответ с ID {id} не найден");
    }

    // PATCH: api/answers/5/mark-incorrect
    [HttpPatch("{id}/mark-incorrect")]
    public IActionResult MarkAnswerAsIncorrect(int id)
    {
        if (id == 1)
            return Ok($"Ответ {id} отмечен как неправильный");
        return NotFound($"Ответ с ID {id} не найден");
    }

    // DELETE: api/answers/5
    [HttpDelete("{id}")]
    public IActionResult DeleteAnswer(int id)
    {
        if (id == 1)
            return NoContent();
        return NotFound($"Ответ с ID {id} не найден");
    }

    // DELETE: api/answers/by-question/5
    [HttpDelete("by-question/{questionId}")]
    public IActionResult DeleteAnswersByQuestionId(int questionId)
    {
        if (questionId == 1)
            return NoContent();
        return NotFound($"Ответы для вопроса с ID {questionId} не найдены");
    }

    // GET: api/answers/count/by-question/5
    [HttpGet("count/by-question/{questionId}")]
    public IActionResult GetAnswersCountByQuestionId(int questionId)
    {
        if (questionId == 1)
            return Ok($"Количество ответов для вопроса {questionId}: 4");
        return Ok($"Количество ответов для вопроса {questionId}: 0");
    }

    // GET: api/answers/validate/5
    [HttpGet("validate/{id}")]
    public IActionResult ValidateAnswer(int id)
    {
        if (id == 1)
            return Ok("Ответ правильный");
        else if (id == 2)
            return Ok("Ответ неправильный");
        return NotFound($"Ответ с ID {id} не найден");
    }
}