
using NUnit.Framework;
using MainProject;

namespace ProgramTests;

public class Tests
{
    private Player player;

    [SetUp]
    public void SetUp()
    {
        player = CreatePlayer();
    }

    public Player CreatePlayer()
    {
        return new Player([
            "Aria",
            "Warrior",
            "100",
            "10",
            "50",
            "200",
            "20",
            "15"
        ]);
    }

    // Проверка структуры персонажа

    [Test]
    public void CheckPlayerStructure()
    {
        Assert.Throws<FileNotFormatException>(() =>
            new Player(null!));

        Assert.Throws<FileNotFormatException>(() =>
            new Player(["Aria", "Warrior"]));

        Assert.Throws<FileNotFormatException>(() =>
            new Player([
                "Aria", "Warrior", "100", "10",
                "50", "200", "20", "15", "extra"
            ]));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void CheckPlayerParameters(string value)
    {
        string[] playerInfo = [
            "Aria", "Warrior", "100", "10",
            "50", "200", "20", "15"
        ];

        for (int i = 0; i < playerInfo.Length; i++)
        {
            string[] testInfo = (string[])playerInfo.Clone();
            testInfo[i] = value;

            Assert.Throws<InvalidParametrException>(() =>
                new Player(testInfo));
        }
    }

    [TestCase("0", 2)]
    [TestCase("-1", 2)]
    [TestCase("-1", 3)]
    [TestCase("-1", 4)]
    [TestCase("-1", 5)]
    [TestCase("-1", 6)]
    [TestCase("-1", 7)]
    public void CheckNegativePlayerParameters(string value, int index)
    {
        string[] playerInfo = [
            "Aria", "Warrior", "100", "10",
            "50", "200", "20", "15"
        ];

        playerInfo[index] = value;

        Assert.Throws<InvalidParametrException>(() =>
            new Player(playerInfo));
    }

    [Test]
    public void CheckZeroPlayerParameters()
    {
        Player testPlayer = new([
            "Aria", "Warrior", "100", "0",
            "0", "0", "0", "0"
        ]);

        Assert.That(testPlayer.GetLevel(), Is.EqualTo(0));
        Assert.That(testPlayer.GetEXP(), Is.EqualTo(0));
        Assert.That(testPlayer.GetGold(), Is.EqualTo(0));
    }

    // Проверка получения информации о персонаже

    [Test]
    public void CheckPlayerInfo()
    {
        string info = player.ShowInfo();

        Assert.That(info, Does.Contain("Aria"));
        Assert.That(info, Does.Contain("Warrior"));
        Assert.That(info, Does.Contain("10"));
        Assert.That(info, Does.Contain("50"));
        Assert.That(info, Does.Contain("100"));
        Assert.That(info, Does.Contain("200"));
    }

    // Проверка получения и изменения здоровья

    [Test]
    public void ChangePlayerHealth()
    {
        player.TakeDamage(30);
        Assert.That(player.GetHealth(), Is.EqualTo(70));

        player.RestoreHealth(20);
        Assert.That(player.GetHealth(), Is.EqualTo(90));

        player.RestoreHealth(100);
        Assert.That(player.GetHealth(), Is.EqualTo(100));
    }

    [Test]
    public void CheckPlayerDeath()
    {
        player.TakeDamage(100);

        Assert.That(player.GetHealth(), Is.EqualTo(0));

        player.TakeDamage(50);

        Assert.That(player.GetHealth(), Is.EqualTo(0));
    }

    [Test]
    public void CheckInvalidHealthParameters()
    {
        Assert.Throws<InvalidParametrException>(() =>
            player.TakeDamage(-1));

        Assert.Throws<InvalidParametrException>(() =>
            player.RestoreHealth(-1));
    }

    // Проверка изменения опыта

    [Test]
    public void ChangePlayerEXP()
    {
        player.SetEXP(50);

        Assert.That(player.GetEXP(), Is.EqualTo(100));
    }

    [Test]
    public void CheckInvalidEXP()
    {
        Assert.Throws<InvalidParametrException>(() =>
            player.SetEXP(-1));
    }

    [Test]
    public void CheckEXPOverflow()
    {
        Player testPlayer = new([
            "Aria", "Warrior", "100", "10",
            "2147483647", "200", "20", "15"
        ]);

        Assert.Throws<OverflowException>(() =>
            testPlayer.SetEXP(1));
    }

    // Проверка изменения золота

    [Test]
    public void ChangePlayerGold()
    {
        player.SetGold(50);

        Assert.That(player.GetGold(), Is.EqualTo(250));
    }

    [Test]
    public void SpendPlayerGold()
    {
        player.SpendGold(50);

        Assert.That(player.GetGold(), Is.EqualTo(150));
    }

    [Test]
    public void CheckInvalidGoldParameters()
    {
        Assert.Throws<InvalidParametrException>(() =>
            player.SetGold(-1));

        Assert.Throws<InvalidParametrException>(() =>
            player.SpendGold(-1));
    }

    [Test]
    public void CheckImpossibleSpendGold()
    {
        Assert.Throws<ImpossibleParametrException>(() =>
            player.SpendGold(201));

        Assert.That(player.GetGold(), Is.EqualTo(200));
    }

    [Test]
    public void CheckGoldOverflow()
    {
        Player testPlayer = new([
            "Aria", "Warrior", "100", "10",
            "50", "2147483647", "20", "15"
        ]);

        Assert.Throws<OverflowException>(() =>
            testPlayer.SetGold(1));
    }

    // Проверка изменения уровня

    [Test]
    public void ChangePlayerLevel()
    {
        player.LevelUp(11);

        Assert.That(player.GetLevel(), Is.EqualTo(11));
    }

    [Test]
    public void CheckInvalidPlayerLevel()
    {
        Assert.Throws<InvalidParametrException>(() =>
            player.LevelUp(-1));
    }

    [Test]
    public void CheckImpossiblePlayerLevel()
    {
        Assert.Throws<ImpossibleParametrException>(() =>
            player.LevelUp(9));

        Assert.That(player.GetLevel(), Is.EqualTo(10));
    }

    [Test]
    public void CheckEqualPlayerLevel()
    {
        player.LevelUp(10);

        Assert.That(player.GetLevel(), Is.EqualTo(10));
    }

    // Проверка инвентаря

    [Test]
    public void AddItemToInventory()
    {
        player.AddItem("Sword");

        Assert.That(player.ShowInventory(), Does.Contain("sword"));
        Assert.That(player.ShowInventory(), Does.Contain("1"));
    }

    [Test]
    public void AddSameItemToInventory()
    {
        player.AddItem("Sword");
        player.AddItem("sword");

        Assert.That(player.ShowInventory(), Does.Contain("sword"));
        Assert.That(player.ShowInventory(), Does.Contain("2"));
    }

    [Test]
    public void CheckItemNameNormalization()
    {
        player.AddItem("  SWORD  ");

        Assert.That(player.ShowInventory(), Does.Contain("sword"));
    }

    [Test]
    public void RemoveItemFromInventory()
    {
        player.AddItem("Sword");
        player.RemoveItem("Sword");

        Assert.That(player.ShowInventory(), Does.Not.Contain("sword"));
    }

    [Test]
    public void RemoveOneItemFromInventory()
    {
        player.AddItem("Sword");
        player.AddItem("Sword");

        player.RemoveItem("Sword");

        Assert.That(player.ShowInventory(), Does.Contain("sword"));
        Assert.That(player.ShowInventory(), Does.Contain("1"));
    }

    [Test]
    public void CheckEmptyInventory()
    {
        Assert.That(player.ShowInventory(), Is.EqualTo("|empty|"));
    }

    [Test]
    public void CheckInvalidItemNames()
    {
        Assert.Throws<InvalidOperationException>(() =>
            player.AddItem(""));

        Assert.Throws<InvalidOperationException>(() =>
            player.AddItem("   "));

        Assert.Throws<InvalidOperationException>(() =>
            player.AddItem(null!));

        Assert.Throws<InvalidOperationException>(() =>
            player.RemoveItem(""));

        Assert.Throws<InvalidOperationException>(() =>
            player.RemoveItem("   "));

        Assert.Throws<InvalidOperationException>(() =>
            player.RemoveItem(null!));
    }

    [Test]
    public void CheckRemovingNonexistentItem()
    {
        Assert.Throws<InvalidOperationException>(() =>
            player.RemoveItem("Sword"));
    }
}
