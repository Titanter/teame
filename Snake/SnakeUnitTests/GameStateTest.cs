using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Snake;

namespace SnakeUnitTests
{
    [TestClass]
    public class GameStateTest
    {
        [TestMethod]

        public void testLoad()
        {
            //Arrange/act

            GameState gs = GameState.Load("sampleGrid.txt");

            //Assert

            Assert.IsNotNull(gs);

        }
    }
}
