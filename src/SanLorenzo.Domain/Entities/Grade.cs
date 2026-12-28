using SanLorenzo.Domain.Common;

namespace SanLorenzo.Domain.Entities;

/// <summary>
/// Notas de un alumno en un curso y periodo, en escala vigesimal (0 a 20).
/// Las notas solo se cambian con SetScores, así el promedio nunca queda desactualizado.
/// </summary>
public class Grade
{
    public const decimal MinScore = 0m;
    public const decimal MaxScore = 20m;

    public int Id { get; private set; }
    public int StudentId { get; private set; }
    public int CourseId { get; private set; }
    public string Term { get; private set; } = string.Empty;

    public decimal Score1 { get; private set; }
    public decimal Score2 { get; private set; }
    public decimal Score3 { get; private set; }
    public decimal Score4 { get; private set; }
    public decimal Score5 { get; private set; }
    public decimal Average { get; private set; }

    public Student Student { get; private set; } = null!;
    public Course Course { get; private set; } = null!;

    // Constructor vacío que usa EF Core al leer de la base de datos.
    private Grade() { }

    public Grade(int studentId, int courseId, string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            throw new DomainException("El periodo es obligatorio.");

        StudentId = studentId;
        CourseId = courseId;
        Term = term.Trim();
    }

    public void SetScores(decimal score1, decimal score2, decimal score3, decimal score4, decimal score5)
    {
        decimal[] scores = [score1, score2, score3, score4, score5];

        if (scores.Any(s => s < MinScore || s > MaxScore))
            throw new DomainException($"Cada nota debe estar entre {MinScore} y {MaxScore}.");

        Score1 = score1;
        Score2 = score2;
        Score3 = score3;
        Score4 = score4;
        Score5 = score5;
        Average = Math.Round(scores.Average(), 2, MidpointRounding.AwayFromZero);
    }
}