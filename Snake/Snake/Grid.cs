using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    class Grid
    {
        public ICollidable[,] grid;

        public ICollidable this[int x,int y]
        {
            get { return grid[x, y]; }
            set { grid[x, y] = value; }
        }

        public Grid(ICollidable[,] grid)
        {
            this.grid = grid;
        }

        public void AddNewTokens(ICollidable c)
        {
           
        }

        public void AddEventListeners(ScoreAndLives sl)
        {
            foreach(ICollidable c in grid)
            {       if(c != null)
                {
                    c.collision += this.AddNewTokens;
                    c.collision += sl.AddPointsAndLives;
                }
            }
        }
    }
}
