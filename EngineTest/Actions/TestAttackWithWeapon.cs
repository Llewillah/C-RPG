namespace EngineTest;

using System;
using Engine.Actions;
using Engine.Factories;
using Engine.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class TestAttackWithWeapon
{
    [TestMethod]
    public void Test_Constructor()
    {
        GameItem dagger = ItemFactory.CreateGameItem(001);

        AttackWithWeapon attackWithWeapon = new AttackWithWeapon(dagger, 1, 5);

        Assert.IsNotNull(attackWithWeapon);
    }
}
