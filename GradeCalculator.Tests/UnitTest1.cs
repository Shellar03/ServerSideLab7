
using Microsoft.VisualStudio.TestTools.UnitTesting;
using GradeCalculator;

namespace GradeCalculator.Tests;

[TestClass]
public class UnitTest1
{
    [TestMethod]
    public void GetLetterGrade_ReturnsA_WhenGradeIs90()
    {
        var result = GradeService.GetLetterGrade(90);

        Assert.AreEqual("A", result);
    }

    [TestMethod]
    public void GetLetterGrade_ReturnsF_WhenGradeIsBelow60()
    {
        var result = GradeService.GetLetterGrade(45);

        Assert.AreEqual("F", result);
    }

    [TestMethod]
    public void CalculateAverage_ReturnsCorrectAverage()
    {
        double[] grades = { 80, 90, 100 };

        var result = GradeService.CalculateAverage(grades);

        Assert.AreEqual(90, result);
    }

    [TestMethod]
    public void GetLetterGrade_ThrowsException_WhenGradeIsInvalid()
    {
        try
        {
            GradeService.GetLetterGrade(110);
            Assert.Fail("Expected ArgumentOutOfRangeException was not thrown.");
        }
        catch (ArgumentOutOfRangeException)
        {
            // Expected exception.
        }
    }
}
