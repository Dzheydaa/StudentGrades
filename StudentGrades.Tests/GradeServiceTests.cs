using NUnit.Framework;
using StudentGrades;

namespace StudentGrades.Tests;

[TestFixture]
public class GradeServiceTests
{
    // Примерен тест: служи само за проверка на настройката.
    [Test]
    public void IsPassing_AverageFour_ReturnsTrue()
    {
        var service = new GradeService();

        bool result = service.IsPassing(4.0);

        Assert.That(result, Is.True);
    }

    //1
    [TestCase(new int[] { 2, 3, 6 }, 11.0/3.0)]
    [TestCase(new int[] { 4, 4, 4 }, 4.0)]
    public void CalculateAverage_Test(int[] grades, double expected)
    {
        var service = new GradeService();
        Assert.That(service.CalculateAverage(grades), Is.EqualTo(expected).Within(0.0001));
    }

    //2
    [TestCase(2.99, false)]
    [TestCase(3.00, true)]
    [TestCase(3.01, true)]

    public void IsPassing_Test(double average, bool expected)
    {
        var service = new GradeService();

        Assert.That(service.IsPassing(average), Is.EqualTo(expected));
    }

    //3

    [TestCase(new int[] {3,5,6}, 6)]
    [TestCase(new int[] { 6, 4, 3 }, 6)]
    [TestCase(new int[] { 4 }, 4)]

    public void GetHighestGrade_Test(int[] grades, int expected)
    {
        var service = new GradeService();

        Assert.That(service.GetHighestGrade(grades), Is.EqualTo(expected));
    }

    //4


    [Test]
    public void CountExcellent_Test1()
    {
        var service = new GradeService();
        int result = service.CountExcellent(new int[] { 6, 4, 5, 6 });

        Assert.That(result, Is.EqualTo(2));
    }

    // Добавете тук своите тестове за четирите метода.
    // Използвайте [Test], [TestCase], Assert.That и Assert.Throws.
}
