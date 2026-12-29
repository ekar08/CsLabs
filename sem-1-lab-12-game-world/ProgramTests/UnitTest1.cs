
using NUnit.Framework;
using System.Text;

[TestFixture]
public class PlayerTests
{
    [Test]
    public void Player_Created_HasFullHealth()
    {
        Player player = new Player();

        Assert.That(player.Health, Is.EqualTo(30));
    }

    [TestCase(-10, 20)]
    [TestCase(-30, 0)]
    [TestCase(-40, 0)]
    [TestCase(5, 30)]
    public void ChangeHealth_ChangesHealthWithinLimits(int change, int expectedHealth)
    {
        Player player = new Player();

        player.ChangeHealth(change);

        Assert.That(player.Health, Is.EqualTo(expectedHealth));
    }

    [Test]
    public void ChangeHealth_ReturnsActualHealthChange()
    {
        Player player = new Player();

        int result = player.ChangeHealth(-40);

        Assert.That(result, Is.EqualTo(-30));
    }

    [Test]
    public void ChangeHealth_WhenHealthIsZero_CanRestoreHealth()
    {
        Player player = new Player();
        player.ChangeHealth(-30);

        player.ChangeHealth(5);

        Assert.That(player.Health, Is.EqualTo(5));
    }
}

[TestFixture]
public class MonsterTests
{
    [Test]
    public void Interact_ReducesPlayerHealthByTen()
    {
        Player player = new Player();
        Monster monster = new Monster(new GameReplay.ReplayCell { X = 1, Y = 1 });

        monster.Interact(player);

        Assert.That(player.Health, Is.EqualTo(20));
    }

    [Test]
    public void Interact_WhenPlayerHasLessThanTenHealth_SetsHealthToZero()
    {
        Player player = new Player();
        player.ChangeHealth(-25);

        Monster monster = new Monster(new GameReplay.ReplayCell { X = 1, Y = 1 });

        monster.Interact(player);

        Assert.That(player.Health, Is.EqualTo(0));
    }

    [Test]
    public void Monster_Created_HasCorrectMapSymbol()
    {
        Monster monster = new Monster(new GameReplay.ReplayCell { X = 1, Y = 1 });

        Assert.That(monster.MapSymbol, Is.EqualTo('M'));
    }
}

[TestFixture]
public class FireTests
{
    [Test]
    public void Interact_RestoresFiveHealth()
    {
        Player player = new Player();
        player.ChangeHealth(-10);

        Fire fire = new Fire(new GameReplay.ReplayCell { X = 1, Y = 1 });

        fire.Interact(player);

        Assert.That(player.Health, Is.EqualTo(25));
    }

    [Test]
    public void Interact_DoesNotExceedMaxHealth()
    {
        Player player = new Player();
        player.ChangeHealth(-2);

        Fire fire = new Fire(new GameReplay.ReplayCell { X = 1, Y = 1 });

        fire.Interact(player);

        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Interact_WhenHealthIsFull_DoesNotChangeHealth()
    {
        Player player = new Player();
        Fire fire = new Fire(new GameReplay.ReplayCell { X = 1, Y = 1 });

        fire.Interact(player);

        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Fire_Created_HasCorrectMapSymbol()
    {
        Fire fire = new Fire(new GameReplay.ReplayCell { X = 1, Y = 1 });

        Assert.That(fire.MapSymbol, Is.EqualTo('F'));
    }
}

[TestFixture]
public class ChestTests
{
    [Test]
    public void Interact_FirstTime_OpensChest()
    {
        Player player = new Player();
        Chest chest = new Chest(new GameReplay.ReplayCell { X = 1, Y = 1 });

        chest.Interact(player);

        Assert.That(chest.isOpen, Is.True);
    }

    [Test]
    public void Interact_FirstTime_ChangesMapSymbol()
    {
        Player player = new Player();
        Chest chest = new Chest(new GameReplay.ReplayCell { X = 1, Y = 1 });

        chest.Interact(player);

        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
    }

    [Test]
    public void Interact_FirstTime_SetsIsUpdateToTrue()
    {
        Player player = new Player();
        Chest chest = new Chest(new GameReplay.ReplayCell { X = 1, Y = 1 });

        chest.Interact(player);

        Assert.That(chest.isUpdate, Is.True);
    }

    [Test]
    public void Interact_SecondTime_DoesNotChangeState()
    {
        Player player = new Player();
        Chest chest = new Chest(new GameReplay.ReplayCell { X = 1, Y = 1 });

        chest.Interact(player);
        chest.isUpdate = false;

        chest.Interact(player);

        Assert.That(chest.isOpen, Is.True);
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(chest.isUpdate, Is.False);
    }

    [Test]
    public void Interact_TwiceWithSameChest_ReturnsDifferentMessages()
    {
        Player player = new Player();
        Chest chest = new Chest(new GameReplay.ReplayCell { X = 1, Y = 1 });

        string firstResult = chest.Interact(player);
        string secondResult = chest.Interact(player);

        Assert.That(secondResult, Is.Not.EqualTo(firstResult));
    }
}

[TestFixture]
public class TrapTests
{
    [Test]
    public void Interact_ReducesPlayerHealthByFifteen()
    {
        Player player = new Player();
        Trap trap = new Trap(new GameReplay.ReplayCell { X = 1, Y = 1 });

        trap.Interact(player);

        Assert.That(player.Health, Is.EqualTo(15));
    }

    [Test]
    public void Interact_FirstTime_ChangesMapSymbol()
    {
        Player player = new Player();
        Trap trap = new Trap(new GameReplay.ReplayCell { X = 1, Y = 1 });

        trap.Interact(player);

        Assert.That(trap.MapSymbol, Is.EqualTo('t'));
    }

    [Test]
    public void Interact_FirstTime_SetsIsUpdateToTrue()
    {
        Player player = new Player();
        Trap trap = new Trap(new GameReplay.ReplayCell { X = 1, Y = 1 });

        trap.Interact(player);

        Assert.That(trap.isUpdate, Is.True);
    }

    [Test]
    public void Interact_SecondTime_DoesNotDamagePlayer()
    {
        Player player = new Player();
        Trap trap = new Trap(new GameReplay.ReplayCell { X = 1, Y = 1 });

        trap.Interact(player);
        trap.Interact(player);

        Assert.That(player.Health, Is.EqualTo(15));
    }

    [Test]
    public void Interact_SecondTime_DoesNotChangeSymbol()
    {
        Player player = new Player();
        Trap trap = new Trap(new GameReplay.ReplayCell { X = 1, Y = 1 });

        trap.Interact(player);
        trap.isUpdate = false;

        trap.Interact(player);

        Assert.That(trap.MapSymbol, Is.EqualTo('t'));
        Assert.That(trap.isUpdate, Is.False);
    }
}

[TestFixture]
public class NotInteractiveTests
{
    [Test]
    public void Interact_DoesNotChangePlayerHealth()
    {
        Player player = new Player();
        NotInteractive obj = new NotInteractive(
            new GameReplay.ReplayCell { X = 1, Y = 1 }, '#');

        obj.Interact(player);

        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Interact_ReturnsCorrectMessage()
    {
        Player player = new Player();
        NotInteractive obj = new NotInteractive(
            new GameReplay.ReplayCell { X = 1, Y = 1 }, '#');

        string result = obj.Interact(player);

        Assert.That(result, Is.EqualTo("Объект для взаимодействия отсутствует."));
    }

    [Test]
    public void NotInteractive_Created_HasGivenMapSymbol()
    {
        NotInteractive obj = new NotInteractive(
            new GameReplay.ReplayCell { X = 1, Y = 1 }, '#');

        Assert.That(obj.MapSymbol, Is.EqualTo('#'));
    }
}

[TestFixture]
public class StringBuilderExtensionTests
{
    [Test]
    public void AppendGameEvent_AddsTextToStringBuilder()
    {
        StringBuilder log = new StringBuilder();

        log.AppendGameEvent("Первое событие");

        Assert.That(log.ToString(), Is.EqualTo("Первое событие"));
    }

    [Test]
    public void AppendGameEvent_AddsTextWithoutRemovingPreviousText()
    {
        StringBuilder log = new StringBuilder();
        log.AppendGameEvent("Первое событие");
        log.AppendGameEvent("Второе событие");

        Assert.That(log.ToString(), Is.EqualTo("Первое событиеВторое событие"));
    }
}
