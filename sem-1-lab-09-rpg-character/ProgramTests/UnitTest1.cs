using MainProject;
namespace ProgramTests;


public class Tests
{
    [Test]
    public void LoadStartData()
    {
        string testData1 = "Aria|Mage|100|1|-5|-3|12|5";
        string[] testPlayerInfo1 = testData1.Split('|');

        Assert.Throws<InvalidParametrException>(() =>
        {
            Player testPlayer = new Player(testPlayerInfo1);
        });

        string testData2 = "|Mage|100|1|five|-3|12|5";
        string[] testPlayerInfo2 = testData2.Split('|');
        Assert.Throws<InvalidParametrException>(() =>
        {
            Player testPlayer = new Player(testPlayerInfo2);
        });

        Assert.Throws<FileNotFormatException>(() =>
        {
            Player testPlayer = new Player(null);
        });

        Assert.Throws<FileNotFormatException>(() =>
        {
            Player testPlayer = new Player(["Aria","Mage"]);
        });


    }

}
