using MainProject;
namespace ProgramTests;


public class Tests
{
    [Test]
    public void LoadStartData()
    {
        string testData = "Aria|Mage|100|1|-5|-3|12|5";
        string[] testPlayerInfo = testData.Split('|');

        Assert.Throws<InvalidParametrException>(() =>
        {
            Player testPlayer = new Player(testPlayerInfo);
        });
    }
}
