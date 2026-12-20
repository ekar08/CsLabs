using System.IO;
using NUnit.Framework;
using GameReplay;

public class WorldTests
{
    [Test]
    public void Interact_ChangesPlayerHealthDependingOnObject()
    {
        Player player = new Player();
        Monster monster = new Monster(new ReplayCell(5,1));
        Fire fire = new Fire(new ReplayCell(5,4));

        monster.Interact(player);
        Assert.That(player.Health, Is.EqualTo(20));

        fire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(25));
    }

    [Test]
    public void Interact_TwiceWithSameChest_ReportsDifferentResults()
    {
        Player player = new Player();
        Chest chest = new Chest(new ReplayCell(7,3));
        string firstResult = chest.Interact(player);
        string secondResult = chest.Interact(player);

        Assert.That(secondResult, Is.Not.EqualTo(firstResult));
    }
}