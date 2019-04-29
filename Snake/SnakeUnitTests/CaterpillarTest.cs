using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Snake;

namespace SnakeUnitTests
{
    [TestClass]
    public class CaterpillarTest
    {
        [TestMethod]
        public void testConstructor()
        {
            //Arrange/Act

            GameState gs = GameState.Load("sampleGrid.txt");
            Caterpillar c = gs.Caterpillar;

            //Assert

            Assert.IsNotNull(c);
        }

        [TestMethod]
        public void testUpdate()
        {
            //Arrange

            GameState gs = GameState.Load("sampleGrid.txt");
            Caterpillar c = gs.Caterpillar;
            Point p = new Point(c.points.Last().x, c.points.Last().y + 3);

            //Act

            c.Update();
            c.Update();
            c.Update();

            //Assert

            Assert.AreEqual(p, c.points.Last(), "Position of caterpillar is as expected");
        }

        [TestMethod]
        public void testChangeDirection()
        {
            //Arrange

            GameState gs = GameState.Load("sampleGrid.txt");
            Caterpillar c = gs.Caterpillar;
            Point p = new Point(c.points.Last().x, c.points.Last().y + 2);

            //Act

            c.Update();
            c.ChangeDirection(Direction.LEFT);
            c.Update();
            c.ChangeDirection(Direction.DOWN);
            c.Update();
            c.ChangeDirection(Direction.LEFT);
            c.Update();
            c.ChangeDirection(Direction.UP);
            c.Update();
            c.Update();
            c.ChangeDirection(Direction.RIGHT);
            c.Update();
            c.Update();

            //Assert

            Assert.AreEqual(p, c.points.Last(), "Position of caterpillar is as expected");
        }

        [TestMethod]
        public void testExtCollision()
        {
            //Arrange

            GameState gs = GameState.Load("sampleGrid.txt");
            Caterpillar c = gs.Caterpillar;
            int livesAfter = gs.ScoreAndLives.Lives - 1;

            //Act

            c.Update();
            c.Update();
            c.Update();
            c.Update();

            //Assert

            Assert.AreEqual(livesAfter, gs.ScoreAndLives.Lives, "Collision detected and lives are reduced");

        }

        [TestMethod]
        public void testSelfCollision()
        {
            //Arrange

            GameState gs = GameState.Load("sampleGrid.txt");
            Caterpillar c = gs.Caterpillar;
            int livesAfter = gs.ScoreAndLives.Lives - 1;

            //Act

            c.Grow(2);
            c.ChangeDirection(Direction.LEFT);
            c.Grow(2);
            c.ChangeDirection(Direction.DOWN);
            c.Update();
            c.ChangeDirection(Direction.RIGHT);
            c.Update();
            c.ChangeDirection(Direction.UP);
            c.Update();

            //Assert

            Assert.AreEqual(livesAfter, gs.ScoreAndLives.Lives, "Collision detected and lives are reduced");

        }

        [TestMethod]
        public void testReset()
        {
            //Arrange

            GameState gs = GameState.Load("sampleGrid.txt");
            Caterpillar c = gs.Caterpillar;
            Point respawn = new Point(5, 5);

            //Act

            c.Grow(2);
            c.ChangeDirection(Direction.LEFT);
            c.Grow(2);
            c.ChangeDirection(Direction.DOWN);
            c.Update();
            c.ChangeDirection(Direction.RIGHT);
            c.Update();
            c.ChangeDirection(Direction.UP);
            c.Update();

            //Assert

            Assert.AreEqual(respawn, c.points.Last(), "Game is reset");
            Assert.AreEqual(Direction.UP, c.Direction, "Game is reset");

        }

        [TestMethod]
        public void testGrow()
        {
            //Arrange

            GameState gs = GameState.Load("sampleGrid.txt");
            Caterpillar c = gs.Caterpillar;
            int length = c.points.Count + 2;

            //Act

            c.Grow(2);

            //Assert

            Assert.AreEqual(length, c.points.Count, "Caterpillar grows");

        }

        [TestMethod]
        public void testShrink()
        {
            //Arrange

            GameState gs = GameState.Load("sampleGrid.txt");
            Caterpillar c = gs.Caterpillar;
            int length = c.points.Count + 2 - 1;

            //Act

            c.Grow(2);
            c.Shrink(1);

            //Assert

            Assert.AreEqual(length, c.points.Count, "Caterpillar shrinks");

        }
    }
}
