using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    class Grid
    {
        private ICollidable[,] grid;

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
            if(c is CaterpillarGrower)
            {
                c.Grow(c.NumNewTokens);
            } else if (c is CaterpillarShrinker)
            {
                c.Shrink(c.NumNewTokens);
            }
        }

        public void AddEventListeners(ScoreAndLives sl)
        {
            foreach(ICollidable c in grid)
            {
                    c.collision += this.AddNewTokens;
                    c.collision += sl.AddPointsAndLives;
            }
        }
    }
}
