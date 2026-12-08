
namespace GradeCalculator;

public class GradeService
{
    public static string GetLetterGrade(double percentage)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentOutOfRangeException(nameof(percentage));

        if (percentage >= 90) return "A";
        if (percentage >= 80) return "B";
        if (percentage >= 70) return "C";
        if (percentage >= 60) return "D";

        return "F";
    }

    public static double CalculateAverage(double[] grades)
    {
        if (grades == null || grades.Length == 0)
            throw new ArgumentException("Grades cannot be empty.");

        return grades.Average();
    }
}
