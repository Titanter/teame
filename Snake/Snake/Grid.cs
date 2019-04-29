using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public class Grid
    {
        public ICollidable[,] grid;
        private ScoreAndLives sl;
        public ICollidable this[int x, int y]
        {
            get { return grid[x, y]; }
            set { grid[x, y] = value; }
        }

        public Grid(ICollidable[,] grid, ScoreAndLives sl)
        {
            this.grid = grid;
            this.sl = sl;
        }

        public void AddNewTokens(ICollidable c)
        {
            for (int i = 0; i < c.NumNewTokens; i++)
            {
                this.addOneToken();
            }
        }

        public void addOneToken()
        {
            Random rn = new Random();
            int x = rn.Next(1, grid.GetLength(0) - 1);
            int y = rn.Next(1, grid.GetLength(1) - 1); ;
            while (grid[x, y] != null)
            {
                x = rn.Next(1, grid.GetLength(0) - 1);
                y = rn.Next(1, grid.GetLength(1) - 1); ;
            }
            int chance = rn.Next(3);
            this.insertTokenAtPoint(x, y, chance);
            //chance = 0;
            /*ICollidable newC;
            if (chance == 0)
            {
                newC = new CaterpillarGrower();
            }
            else
            {
                newC = new CaterpillarShrinker();
            }

            newC.collision += this.AddNewTokens;
            newC.collision += sl.AddPointsAndLives;
            newC.collision += (c) => grid[x, y] = null;
        grid[x, y] = newC;*/
        }

        public void insertTokenAtPoint(int x, int y, int type)
        {
            ICollidable newC;
            if (type <= 1)
            {
                newC = new CaterpillarGrower();
            }
            else
            {
                newC = new CaterpillarShrinker();
            }
            newC.collision += this.AddNewTokens;
            newC.collision += sl.AddPointsAndLives;
            newC.collision += (c) => grid[x, y] = null;
            grid[x, y] = newC;
        }

        public void AddEventListeners(ScoreAndLives sl)
        {
            foreach (ICollidable c in grid)
            {
                if (c != null)
                {
                    c.collision += this.AddNewTokens;
                    c.collision += sl.AddPointsAndLives;
                }
            }
        }
    }
}
