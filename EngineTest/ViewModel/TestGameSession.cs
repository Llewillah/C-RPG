using Engine.ViewModels;
namespace EngineTest;

[TestClass]
public class TestGameSession
{
    [TestMethod]
    public void TestCreateGameSession() 
    {
        GameSession gameSession = new GameSession();

        Assert.IsNotNull(gameSession.currentPlayer);
        Assert.AreEqual("Home", gameSession.currentLocation.name);
    }

    [TestMethod]
    public void TestPlayerRespawns() 
    {
        GameSession gameSession = new GameSession();

        gameSession.currentPlayer.TakeDamage(999);

        Assert.AreEqual("Home", gameSession.currentLocation.name);
        Assert.AreEqual(gameSession.currentPlayer.level * 10, gameSession.currentPlayer.currentHitPoints);
    }
}
