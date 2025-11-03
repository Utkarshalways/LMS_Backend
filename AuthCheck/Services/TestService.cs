using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.EntityFrameworkCore;

public class TestService : ITestService
{
    private readonly MyDbContext _context;

    public TestService(MyDbContext context)
    {
        _context = context;
    }

    public async Task<TestResponseDto> CreateTestAsync(CreateTestDto dto)
    {
        var test = new Test { Title = dto.Title, TestQuestions = new List<TestQuestion>() , CourseId = dto.CourseId };
        int position = 1;
        foreach (var q in dto.QuestionIds)
            test.TestQuestions.Add(new TestQuestion { QuestionId = q, Position = position++ });
        _context.Tests.Add(test);
        await _context.SaveChangesAsync();

        return new TestResponseDto
        {
            TestId = test.TestId,
            Title = test.Title,
            TestQuestions = test.TestQuestions.Select(q => new TestQuestionDto
            {
                QuestionId = q.QuestionId,
                Position = q.Position
            }).ToList()
        };
    }

    public async Task<QuestionResponseDto> AddQuestionAsync(CreateQuestionDto q)
    {
        var questionEntity = new Question
        {
            Text = q.Text,
            AnswerKey = q.AnswerKey,
            Options = q.Options.Select(opt => new Option { Text = opt.Text }).ToList()
        };
        _context.Questions.Add(questionEntity);
        await _context.SaveChangesAsync();

        return new QuestionResponseDto
        {
            QuestionId = questionEntity.QuestionId,
            Text = questionEntity.Text,
            Options = questionEntity.Options.Select(opt => new OptionResponseDto
            {
                OptionId = opt.OptionId,
                Text = opt.Text
            }).ToList()
        };
    }

    public async Task<List<TestDto>> GetTestsAsync()
    {
        var tests = await _context.Tests
            .Include(t => t.TestQuestions)
                .ThenInclude(tq => tq.Question)
                    .ThenInclude(q => q.Options)
            .ToListAsync();

        return tests.Select(test => new TestDto
        {
            TestId = test.TestId,
            Title = test.Title,
            CourseId = test.CourseId,
            TestQuestions = test.TestQuestions.Select(tq => new TestQuestionDto
            {
                QuestionId = tq.QuestionId,
                Position = tq.Position,
                Question = tq.Question == null ? null : new QuestionDto
                {
                    QuestionId = tq.Question.QuestionId,
                    Text = tq.Question.Text,
                    Options = tq.Question.Options.Select(opt => new OptionDto
                    {
                        OptionId = opt.OptionId,
                        Text = opt.Text
                    }).ToList()
                }
            }).ToList()
        }).ToList();
    }

    public async Task<TestDto?> GetTestAsync(int testId)
    {
        var test = await _context.Tests
            .Where(t => t.TestId == testId)
            .Include(t => t.TestQuestions)
                .ThenInclude(tq => tq.Question)
                    .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync();

        if (test == null)
            return null;

        return new TestDto
        {
            TestId = test.TestId,
            Title = test.Title,
            TestQuestions = test.TestQuestions.Select(tq => new TestQuestionDto
            {
                QuestionId = tq.QuestionId,
                Position = tq.Position,
                Question = tq.Question == null ? null : new QuestionDto
                {
                    QuestionId = tq.Question.QuestionId,
                    Text = tq.Question.Text,
                    Options = tq.Question.Options.Select(opt => new OptionDto
                    {
                        OptionId = opt.OptionId,
                        Text = opt.Text
                    }).ToList()
                }
            }).ToList()
        };
    }

    public async Task<List<QuestionDetailsDto>> GetQuestionsAsync()
    {
        var questions = await _context.Questions
            .Include(q => q.Options)
            .ToListAsync();

        return questions.Select(q => new QuestionDetailsDto
        {
            QuestionId = q.QuestionId,
            Text = q.Text,
            AnswerKey = q.AnswerKey,
            Options = q.Options.Select(o => new OptionDetailsDto
            {
                OptionId = o.OptionId,
                Text = o.Text
            }).ToList()
        }).ToList();
    }

    public async Task<TestAttemptResultDto> AttemptTestAsync(int testId, AttemptDto dto)
    {
        var attempt = new TestAttempt
        {
            TestId = testId,
            UserId = dto.UserId,
            StartTime = DateTime.UtcNow,
            EndTime = DateTime.UtcNow,
            Answers = new List<TestAttemptAnswer>()
        };
        int score = 0;
        foreach (var ans in dto.Answers)
        {
            attempt.Answers.Add(new TestAttemptAnswer
            {
                QuestionId = ans.QuestionId,
                OptionId = ans.OptionId
            });
            var question = await _context.Questions.FindAsync(ans.QuestionId);
            var chosenOption = await _context.Options.FindAsync(ans.OptionId);
            if (question != null && chosenOption != null && chosenOption.Text == question.AnswerKey)
                score += 1;
        }
        attempt.Score = score;
        _context.TestAttempts.Add(attempt);
        await _context.SaveChangesAsync();
        return new TestAttemptResultDto { TestAttemptId = attempt.TestAttemptId, Score = attempt.Score };
    }

    public async Task<List<TestAttemptDto>> GetTestAttemptsAsync(int testId)
    {
        var attempts = await _context.TestAttempts
            .Where(a => a.TestId == testId)
            .ToListAsync();

        return attempts.Select(a => new TestAttemptDto
        {
            TestAttemptId = a.TestAttemptId,
            UserId = a.UserId,
            Score = a.Score,
            StartTime = a.StartTime,
            EndTime = a.EndTime
        }).ToList();
    }


    public async Task<bool> DeleteTestAsync(int testId)
    {
        var test = await _context.Tests
            .Include(t => t.TestQuestions)
            .Include(t => t.Attempts)
            .FirstOrDefaultAsync(t => t.TestId == testId);

        if (test == null)
            return false;

        if (test.TestQuestions != null)
            _context.TestQuestions.RemoveRange(test.TestQuestions);
        if (test.Attempts != null)
            _context.TestAttempts.RemoveRange(test.Attempts);

        _context.Tests.Remove(test);
        await _context.SaveChangesAsync();
        return true;
    }

}
