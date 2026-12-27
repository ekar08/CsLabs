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

    [Test]
    public void ChangeHealth()
    {
        string testData = "Aria|Mage|100|1|5|3|12|5";
        string[] testPlayerInfo = testData.Split('|');
        
        Player testPlayer = new Player(testPlayerInfo);

        testPlayer.TakeDamage(45);
        Assert.That(testPlayer.GetHealth(), Is.EqualTo(55));

        testPlayer.RestoreHealth(10);
        Assert.That(testPlayer.GetHealth(), Is.EqualTo(65));

        testPlayer.TakeDamage(10000);
        Assert.That(testPlayer.GetHealth(), Is.EqualTo(0));

        testPlayer.RestoreHealth(1000);
        Assert.That(testPlayer.GetHealth(), Is.EqualTo(100));

        Assert.Throws<InvalidParametrException>(() =>
        {
            testPlayer.TakeDamage(-123);
        });

        Assert.Throws<InvalidParametrException>(() =>
        {
            testPlayer.RestoreHealth(-123);
        });
    }

    [Test]
    public void ChangeGold()
    {
        string testData = "Aria|Mage|100|1|5|100|12|5";
        string[] testPlayerInfo = testData.Split('|');
        
        Player testPlayer = new Player(testPlayerInfo);

        testPlayer.SpendGold(45);
        Assert.That(testPlayer.GetGold(), Is.EqualTo(55));

        testPlayer.SetGold(10);
        Assert.That(testPlayer.GetGold(), Is.EqualTo(65));

        Assert.Throws<ImpossibleParametrException>(() =>
        {
            testPlayer.SpendGold(10000);
        });

        Assert.Throws<InvalidParametrException>(() =>
        {
            testPlayer.SpendGold(-123);
        });

        Assert.Throws<InvalidParametrException>(() =>
        {
            testPlayer.SetGold(-123);
        });
    }

}
