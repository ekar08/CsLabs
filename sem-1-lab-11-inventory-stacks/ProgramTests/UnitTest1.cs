
using NUnit.Framework;
using MainProject;

namespace Tests;

[TestFixture]
public class StackTests
{
    // Конструктор

    [Test]
    public void Constructor_ValidParameters_CreatesStack()
    {
        Stack stack = new Stack(" Wood ", 10);

        Assert.That(stack.item, Is.EqualTo("Wood"));
        Assert.That(stack.maxValue, Is.EqualTo(10));
        Assert.That(stack.count, Is.EqualTo(0));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(-100)]
    public void Constructor_InvalidMax_ThrowsException(int max)
    {
        Assert.Throws<InvalidStackParameterException>(
            () => new Stack("Wood", max));
    }


    // CheckStructStack

    [Test]
    public void CheckStructStack_ValidData_DoesNotThrow()
    {
        Stack stack = new Stack("Wood", 10);
        string[] data = { " Wood ", "5" };

        Assert.DoesNotThrow(() => stack.CheckStructStack(data));
        Assert.That(data[0], Is.EqualTo("Wood"));
    }

    [TestCase("", "5")]
    [TestCase("   ", "5")]
    public void CheckStructStack_EmptyItem_ThrowsException(
        string item, string count)
    {
        Stack stack = new Stack("Wood", 10);
        string[] data = { item, count };

        Assert.Throws<InvalidStackParameterException>(
            () => stack.CheckStructStack(data));
    }

    [TestCase("Wood", "")]
    [TestCase("Wood", "   ")]
    public void CheckStructStack_EmptyCount_ThrowsException(
        string item, string count)
    {
        Stack stack = new Stack("Wood", 10);
        string[] data = { item, count };

        Assert.Throws<InvalidStackParameterException>(
            () => stack.CheckStructStack(data));
    }

    [Test]
    public void CheckStructStack_NonIntegerCount_ThrowsException()
    {
        Stack stack = new Stack("Wood", 10);
        string[] data = { "Wood", "abc" };

        Assert.Throws<InvalidStackParameterException>(
            () => stack.CheckStructStack(data));
    }

    [Test]
    public void CheckStructStack_MultipleErrors_ThrowsException()
    {
        Stack stack = new Stack("Wood", 10);
        string[] data = { "", "" };

        var exception = Assert.Throws<InvalidStackParameterException>(
            () => stack.CheckStructStack(data));

        Assert.That(exception!.Message, Does.Contain("Название"));
        Assert.That(exception.Message, Does.Contain("Количество"));
    }


    // SetCount

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(5)]
    [TestCase(10)]
    public void SetCount_ValidCount_SetsCount(int count)
    {
        Stack stack = new Stack("Wood", 10);

        stack.SetCount(count);

        Assert.That(stack.count, Is.EqualTo(count));
    }

    [TestCase(-1)]
    [TestCase(-10)]
    public void SetCount_NegativeCount_ThrowsException(int count)
    {
        Stack stack = new Stack("Wood", 10);

        Assert.Throws<InvalidStackParameterException>(
            () => stack.SetCount(count));
    }

    [Test]
    public void SetCount_CountGreaterThanMax_ThrowsException()
    {
        Stack stack = new Stack("Wood", 10);

        Assert.Throws<InvalidStackParameterException>(
            () => stack.SetCount(11));
    }


    // SplitWithOverflow

    [TestCase(0, new int[] { 0 })]
    [TestCase(5, new int[] { 5 })]
    [TestCase(10, new int[] { 10 })]
    [TestCase(15, new int[] { 10, 5 })]
    [TestCase(20, new int[] { 10, 10 })]
    [TestCase(25, new int[] { 10, 10, 5 })]
    public void SplitWithOverflow_ValidCount_ReturnsCorrectStacks(
        int count, int[] expectedCounts)
    {
        Stack stack = new Stack("Wood", 10);

        List<Stack> result = stack.SplitWithOverflow(count);

        Assert.That(
            result.Select(s => s.count),
            Is.EqualTo(expectedCounts));

        Assert.That(
            result.All(s => s.item == "Wood" && s.maxValue == 10),
            Is.True);

        Assert.That(result.Sum(s => s.count), Is.EqualTo(count));
    }

    [Test]
    public void SplitWithOverflow_OriginalStackIsLast()
    {
        Stack stack = new Stack("Wood", 10);

        List<Stack> result = stack.SplitWithOverflow(25);

        Assert.That(result[^1], Is.SameAs(stack));
    }

    [Test]
    public void SplitWithOverflow_NegativeCount_ThrowsException()
    {
        Stack stack = new Stack("Wood", 10);

        Assert.Throws<InvalidStackParameterException>(
            () => stack.SplitWithOverflow(-1));
    }


    // Оператор +

    [Test]
    public void Addition_ValidStacks_ReturnsCorrectResult()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Wood", 10);

        a.SetCount(3);
        b.SetCount(4);

        List<Stack> result = a + b;

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].count, Is.EqualTo(7));
    }

    [Test]
    public void Addition_Overflow_ReturnsSeveralStacks()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Wood", 10);

        a.SetCount(8);
        b.SetCount(7);

        List<Stack> result = a + b;

        Assert.That(
            result.Select(s => s.count),
            Is.EqualTo(new[] { 10, 5 }));
    }

    [Test]
    public void Addition_DifferentItems_ThrowsException()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Stone", 10);
        Assert.Throws<DifferenceInItemException>(() => 
        {
            var result = a + b;
        });
    }

    [Test]
    public void Addition_DifferentMaxValues_ThrowsException()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Wood", 20);

        Assert.Throws<DifferenceInItemException>(() => 
        {
            var result = a + b;
        });
    }

    [Test]
    public void Addition_IntegerOverflow_ThrowsException()
    {
        Stack a = new Stack("Wood", int.MaxValue);
        Stack b = new Stack("Wood", int.MaxValue);

        a.SetCount(int.MaxValue);
        b.SetCount(int.MaxValue);

        Assert.Throws<OverflowException>(() => 
        {
            var result = a + b;
        });
    }


    // Оператор /

    [Test]
    public void Division_WithoutRemainder_ReturnsEqualStacks()
    {
        Stack stack = new Stack("Wood", 10);
        stack.SetCount(9);

        Stack[] result = stack / 3;

        Assert.That(result.Length, Is.EqualTo(3));
        Assert.That(
            result.Select(s => s.count),
            Is.EqualTo(new[] { 3, 3, 3 }));
    }

    [Test]
    public void Division_WithRemainder_AddsRemainderToFirstStack()
    {
        Stack stack = new Stack("Wood", 10);
        stack.SetCount(10);

        Stack[] result = stack / 3;

        Assert.That(
            result.Select(s => s.count),
            Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void Division_ByOne_ReturnsOriginalCount()
    {
        Stack stack = new Stack("Wood", 10);
        stack.SetCount(7);

        Stack[] result = stack / 1;

        Assert.That(result.Length, Is.EqualTo(1));
        Assert.That(result[0].count, Is.EqualTo(7));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(-5)]
    public void Division_ByNonPositiveNumber_ThrowsException(int divider)
    {
        Stack stack = new Stack("Wood", 10);
        stack.SetCount(5);

        Assert.Throws<IndexOutOfRangeException>(
            () => 
        {
            var result = stack / divider;
        });
    }

    [Test]
    public void Division_DividerGreaterThanCount_ThrowsException()
    {
        Stack stack = new Stack("Wood", 10);
        stack.SetCount(2);

        Assert.Throws<DivideException>(() => 
        {
            var result = stack / 3;
        });
    }


    // Операторы == и !=

    [Test]
    public void Equality_IdenticalStacks_ReturnsTrue()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Wood", 10);

        a.SetCount(5);
        b.SetCount(5);

        Assert.That(a == b, Is.True);
    }

    [Test]
    public void Equality_DifferentItems_ReturnsFalse()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Stone", 10);

        Assert.That(a == b, Is.False);
    }

    [Test]
    public void Equality_DifferentCounts_ReturnsFalse()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Wood", 10);

        a.SetCount(5);
        b.SetCount(7);

        Assert.That(a == b, Is.False);
    }

    [Test]
    public void Equality_DifferentMaxValues_ReturnsFalse()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Wood", 20);

        Assert.That(a == b, Is.False);
    }

    [Test]
    public void Inequality_DifferentStacks_ReturnsTrue()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Stone", 10);

        Assert.That(a != b, Is.True);
    }

    [Test]
    public void Inequality_IdenticalStacks_ReturnsFalse()
    {
        Stack a = new Stack("Wood", 10);
        Stack b = new Stack("Wood", 10);

        Assert.That(a != b, Is.False);
    }


    // ComparisonReport

    [Test]
    public void ComparisonReport_True_ReturnsCorrectMessage()
    {
        Assert.That(
            Stack.ComparisonReport(true),
            Is.EqualTo("Верно."));
    }

    [Test]
    public void ComparisonReport_False_ReturnsCorrectMessage()
    {
        Assert.That(
            Stack.ComparisonReport(false),
            Is.EqualTo("Неверно."));
    }
}
