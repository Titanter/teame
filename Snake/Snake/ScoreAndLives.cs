using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public class ScoreAndLives
    {
        public event OutOfLives OutOfLives;
        public int Score { get; set; }
        public int Lives { get; set; }

        public ScoreAndLives(int lives)
        {
            this.Score = 0;
            this.Lives = lives;
        }
        public void AddPointsAndLives(ICollidable c)
        {
            this.Score += c.Points;
            this.Lives += c.NumLivesGained;
            if (this.Lives == 0) OutOfLives();
        }

        public void CaterpillarDies()
        {
            this.Lives --;
            if (this.Lives == 0) OutOfLives();
        }
    }
}
