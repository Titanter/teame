using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Snake;

namespace SnakeUnitTests
{
    [TestClass]
    public class GridTest
    {
        [TestMethod]
        public void testAddTokens()
        {
            //Arrange

            GameState gs = GameState.Load("sampleGrid.txt");
            Grid g = gs.Grid;

            //Act

            g.insertTokenAtPoint(2, 2, 1);
            g.insertTokenAtPoint(3, 3, 2);


            //Assert

            Assert.IsNotNull(g.grid[2, 2]);
            Assert.IsNotNull(g.grid[3, 3]);

        }


    }
}
