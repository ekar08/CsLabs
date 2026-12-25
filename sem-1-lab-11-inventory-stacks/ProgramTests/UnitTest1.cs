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

        List<Stack> AllStacks = new List<Stack>()
        {
            stack1,
            stack2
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
}
