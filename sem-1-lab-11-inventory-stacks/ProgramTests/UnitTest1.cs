using MainProject;

namespace ProgramTests;

public class Tests
{

    public List<Stack> CreateTestStacks()
    {
        Stack stack1 = new Stack("Камень", 100);
        stack1.SetCount(50);

        Stack stack2 = new Stack("Камень", 100);
        stack2.SetCount(80);

        Stack stack3 = new Stack("Камень", 100);
        stack3.SetCount(10);

        Stack stack4 = new Stack("Железо", 100);
        stack4.SetCount(20);

        Stack stack5 = new Stack("Железо", 100);
        stack5.SetCount(20);

        List<Stack> AllStacks = new List<Stack>()
        {
            stack1,
            stack2,
            stack3,
            stack4,
            stack5
        };
        
        return AllStacks;
    }

    [Test]
    public void Sum_SplitOverflow()
    {
        List<Stack> testStacks = CreateTestStacks();

        List<Stack> result = testStacks[0] + testStacks[1];

        Assert.That(result[0].count, Is.EqualTo(100));
        Assert.That(result[1].count, Is.EqualTo(30));
    }

    [Test]
    public void Sum_DifferentItem()
    {
        List<Stack> testStacks = CreateTestStacks();

        Assert.Throws<DifferenceInItemException>(() =>
        {
            List<Stack> result = testStacks[2] + testStacks[3];
        });
    }

    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        List<Stack> testStacks = CreateTestStacks();

        Stack[] result = testStacks[2] / 3;

        Assert.That(result[0].count, Is.EqualTo(4));
        Assert.That(result[1].count, Is.EqualTo(3));
        Assert.That(result[2].count, Is.EqualTo(3));
    }

    [Test]
    public void Split_ForManyParts()
    {
        List<Stack> testStacks = CreateTestStacks();

        Assert.Throws<DivideException>(() =>
        {
            Stack[] result = testStacks[2] / 11;
        });
    }

    [Test]
    public void Comparison()
    {
        List<Stack> testStacks = CreateTestStacks();

        Assert.That(testStacks[1]==testStacks[2], Is.EqualTo(false));
        Assert.That(testStacks[3]==testStacks[4], Is.EqualTo(true));
    }
}
