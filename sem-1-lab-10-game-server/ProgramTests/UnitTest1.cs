using MainProject;
namespace ProgramTests;

public class Tests
{
    [SetUp]
    public void SetUp()
    {
        Program.ListPlayers.Clear();
        Program.DictionaryPlayers.Clear();
        Program.ListGameRooms.Clear();
    }

    // Создание игрока
    [Test]
    public void CreatePlayer()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);

        Assert.That(player.Login, Is.EqualTo("Aria"));
        Assert.That(player.Level, Is.EqualTo(10));
        Assert.That(player.Health, Is.EqualTo(100));
        Assert.That(player.IsOnline, Is.True);
        Assert.That(player.InRoom, Is.EqualTo(""));
    }

    // Проверка структуры входных данных
    [Test]
    public void CheckPlayerStructure()
    {
        Assert.Throws<FileErrorFormatException>(() =>
        {
            Player player = new Player(null);
        });

        Assert.Throws<FileErrorFormatException>(() =>
        {
            Player player = new Player(["Aria", "10"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["", "10", "100", "true"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["Aria", "", "100", "true"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["Aria", "ten", "100", "true"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["Aria", "10", "", "true"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["Aria", "10", "hundred", "true"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["Aria", "10", "100", "online"]);
        });
    }

    // Проверка логики входных данных
    [Test]
    public void CheckPlayerParameters()
    {
        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["Aria", "-1", "100", "true"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["Aria", "10", "-100", "true"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            Player player = new Player(["Aria", "-1", "-100", "true"]);
        });

        Player player = new Player(["Aria", "0", "0", "false"]);

        Assert.That(player.Level, Is.EqualTo(0));
        Assert.That(player.Health, Is.EqualTo(0));
    }

    // Проверка уникальности логина
    [Test]
    public void CheckPlayerLogin()
    {
        Player player1 = new Player(["Aria", "10", "100", "true"]);

        Program.DictionaryPlayers.Add(player1.Login, player1);

        Assert.Throws<AlreadyExistSomethingException>(() =>
        {
            Player player2 = new Player(["Aria", "20", "200", "false"]);
        });
    }

    // Изменение характеристик
    [Test]
    public void ChangePlayerParameters()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);

        player.ChangeParameter(["Aria", "20", "50", "false"]);

        Assert.That(player.Level, Is.EqualTo(20));
        Assert.That(player.Health, Is.EqualTo(50));
        Assert.That(player.IsOnline, Is.False);

        player.ChangeParameter(["Aria", "0", "0", "true"]);

        Assert.That(player.Level, Is.EqualTo(0));
        Assert.That(player.Health, Is.EqualTo(0));
        Assert.That(player.IsOnline, Is.True);
    }

    // Проверка ошибок при изменении характеристик
    [Test]
    public void ChangePlayerParametersErrors()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);

        Assert.Throws<FileErrorFormatException>(() =>
        {
            player.ChangeParameter(null);
        });

        Assert.Throws<FileErrorFormatException>(() =>
        {
            player.ChangeParameter(["Aria", "10"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            player.ChangeParameter(["Aria", "-10", "100", "true"]);
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            player.ChangeParameter(["Aria", "10", "-100", "true"]);
        });

        Assert.That(player.Level, Is.EqualTo(10));
        Assert.That(player.Health, Is.EqualTo(100));
        Assert.That(player.IsOnline, Is.True);
    }

    // Подключение и отключение игрока
    [Test]
    public void ChangePlayerStatus()
    {
        Player player = new Player(["Aria", "10", "100", "false"]);

        Assert.That(player.IsOnline, Is.False);

        player.SetOnline();

        Assert.That(player.IsOnline, Is.True);

        player.SetOffline();

        Assert.That(player.IsOnline, Is.False);

        player.SetOffline();

        Assert.That(player.IsOnline, Is.False);

        player.SetOnline();

        Assert.That(player.IsOnline, Is.True);
    }

    // Поиск игрока
    [Test]
    public void FindPlayer()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);

        Program.DictionaryPlayers.Add(player.Login, player);

        Player foundPlayer = Program.DictionaryPlayers["Aria"];

        Assert.That(foundPlayer, Is.SameAs(player));
        Assert.That(foundPlayer.Login, Is.EqualTo("Aria"));
    }

    // Создание игровой комнаты
    [Test]
    public void CreateGameRoom()
    {
        GameRoom room = new GameRoom("Main");

        Assert.That(room.Name, Is.EqualTo("Main"));
        Assert.That(room.CountMembers(), Is.EqualTo(0));
    }

    // Проверка имени комнаты
    [Test]
    public void CheckGameRoomName()
    {
        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            GameRoom room = new GameRoom("");
        });

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            GameRoom room = new GameRoom("   ");
        });

        GameRoom room2 = new GameRoom(" Main ");

        Assert.That(room2.Name, Is.EqualTo("Main"));
    }

    // Добавление игрока в комнату
    [Test]
    public void AddPlayerToRoom()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);
        GameRoom room = new GameRoom("Main");

        player.AddInRoom(room.Name);
        room.AddPlayer(player);

        Assert.That(room.CountMembers(), Is.EqualTo(1));
        Assert.That(room.CheckLoginInRoom(player), Is.True);
        Assert.That(player.InRoom, Is.EqualTo("Main"));
    }

    // Проверка добавления повторного игрока
    [Test]
    public void AddDuplicatePlayerToRoom()
    {
        Player player1 = new Player(["Aria", "10", "100", "true"]);
        Player player2 = new Player(["Aria", "20", "200", "false"]);

        GameRoom room = new GameRoom("Main");

        room.AddPlayer(player1);

        Assert.Throws<AlreadyExistSomethingException>(() =>
        {
            room.AddPlayer(player2);
        });

        Assert.That(room.CountMembers(), Is.EqualTo(1));
    }

    // Перемещение игрока между комнатами
    [Test]
    public void MovePlayerBetweenRooms()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);

        GameRoom room1 = new GameRoom("Main");
        GameRoom room2 = new GameRoom("Secondary");

        player.AddInRoom(room1.Name);
        room1.AddPlayer(player);

        room1.RemovePlayer(player);

        player.AddInRoom(room2.Name);
        room2.AddPlayer(player);

        Assert.That(room1.CountMembers(), Is.EqualTo(0));
        Assert.That(room2.CountMembers(), Is.EqualTo(1));
        Assert.That(player.InRoom, Is.EqualTo("Secondary"));
    }

    // Проверка ошибок при добавлении в комнату
    [Test]
    public void AddPlayerToRoomErrors()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);

        Assert.Throws<InvalidPlayerParameterException>(() =>
        {
            player.AddInRoom("");
        });

        player.AddInRoom("Main");

        Assert.Throws<AlreadyInThisRoomException>(() =>
        {
            player.AddInRoom("Main");
        });

        Assert.Throws<AlreadyInRoomException>(() =>
        {
            player.AddInRoom("Secondary");
        });

        Assert.That(player.InRoom, Is.EqualTo("Main"));
    }

    // Удаление игрока из комнаты
    [Test]
    public void RemovePlayerFromRoom()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);
        GameRoom room = new GameRoom("Main");

        player.AddInRoom(room.Name);
        room.AddPlayer(player);

        room.RemovePlayer(player);

        Assert.That(room.CountMembers(), Is.EqualTo(0));
        Assert.That(room.CheckLoginInRoom(player), Is.False);
        Assert.That(player.InRoom, Is.EqualTo(""));
    }

    // Удаление игрока, которого нет в комнате
    [Test]
    public void RemovePlayerNotInRoom()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);
        GameRoom room = new GameRoom("Main");

        Assert.Throws<AlreadyExistSomethingException>(() =>
        {
            room.RemovePlayer(player);
        });

        Assert.That(room.CountMembers(), Is.EqualTo(0));
    }

    // Удаление всех игроков из комнаты
    [Test]
    public void RemoveAllPlayersFromRoom()
    {
        Player player1 = new Player(["Aria", "10", "100", "true"]);
        Player player2 = new Player(["Luna", "20", "80", "false"]);

        GameRoom room = new GameRoom("Main");

        player1.AddInRoom(room.Name);
        player2.AddInRoom(room.Name);

        room.AddPlayer(player1);
        room.AddPlayer(player2);

        room.RemoveAllPlayers();

        Assert.That(room.CountMembers(), Is.EqualTo(0));
        Assert.That(player1.InRoom, Is.EqualTo(""));
        Assert.That(player2.InRoom, Is.EqualTo(""));
    }

    // Проверка удаления игрока не из той комнаты
    [Test]
    public void RemovePlayerFromWrongRoom()
    {
        Player player = new Player(["Aria", "10", "100", "true"]);

        GameRoom room1 = new GameRoom("Main");
        GameRoom room2 = new GameRoom("Secondary");

        player.AddInRoom(room1.Name);
        room1.AddPlayer(player);

        Assert.Throws<NotInThisRoomException>(() =>
        {
            player.RemoveFromRoom(room2.Name);
        });

        Assert.That(player.InRoom, Is.EqualTo("Main"));
        Assert.That(room1.CountMembers(), Is.EqualTo(1));
    }

    // Проверка количества игроков
    [Test]
    public void CountRoomMembers()
    {
        Player player1 = new Player(["Aria", "10", "100", "true"]);
        Player player2 = new Player(["Luna", "20", "80", "false"]);

        GameRoom room = new GameRoom("Main");

        Assert.That(room.CountMembers(), Is.EqualTo(0));

        player1.AddInRoom(room.Name);
        room.AddPlayer(player1);

        Assert.That(room.CountMembers(), Is.EqualTo(1));

        player2.AddInRoom(room.Name);
        room.AddPlayer(player2);

        Assert.That(room.CountMembers(), Is.EqualTo(2));

        room.RemovePlayer(player1);

        Assert.That(room.CountMembers(), Is.EqualTo(1));
    }
}
