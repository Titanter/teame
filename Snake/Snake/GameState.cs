using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    delegate void ExternalCollision(ICollidable c);
    delegate void SelfCollision();
    delegate void OutOfLives();

    class GameState
    {
        public static void Main(String[] args)
        {
            GameState g = GameState.Load("sampleGrid.txt");

        }

        public Caterpillar Caterpillar { get; private set; }
        public Grid Grid { get; private set; }
        public ScoreAndLives ScoreAndLives { get; private set; }
        private bool shouldContinue;

        public GameState(Grid g, Caterpillar c, ScoreAndLives sl)
        {
            this.Grid = g;
            this.Caterpillar = c;
            this.ScoreAndLives = sl;
        }

        public static GameState Load(String file)
        {
            String[] fileContent = File.ReadAllLines(file);
            String[,] rawGrid = new string[fileContent.Length - 3, fileContent[3].Length];
            try
            {
                for (int i = 3; i < fileContent.Length; i++)
                {
                    for (int j = 0; j < fileContent[3].Length; j++)
                    {
                        rawGrid[i - 3, j] = fileContent[i].Substring(j, 1);
                        //Console.Write(fileContent[i].Substring(j, 1));
                    }
                    //Console.WriteLine();
                }

                if(!checkGrid(rawGrid))
                {
                    Console.WriteLine("error with file");
                    return null;
                }

                ICollidable[,] grid = new ICollidable[rawGrid.GetLength(1), rawGrid.GetLength(0)];

                for (int i = 0; i < rawGrid.GetLength(0); i++)
                {
                    for (int j = 0; j < rawGrid.GetLength(1); j++)
                    {
                        switch (rawGrid[i, j])
                        {
                            case "W": grid[j, rawGrid.GetLength(0) - 1 - i] = new Wall();
                                break;
                        }
                    }
                }

                for(int i = 0; i <grid.GetLength(1); i++)
                {
                    for(int j = 0; j< grid.GetLength(0); j++)
                    {
                        //Console.Write(grid[j,i] is Wall ? "W" : " ");

                    }
                    //Console.WriteLine();
                }
                
                
                Grid g = new Grid(grid);
                Caterpillar c = new Caterpillar();
                ScoreAndLives sl = new ScoreAndLives();
                GameState gs = new GameState(g, c, sl);
                g.AddEventListeners(sl);
                //Add event handlers for collision

                c.SelfCollision += sl.CaterpillarDies;
                //Add event handler for GameState

                sl.OutOfLives += gs.SetPause;
                return gs;
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine("error with file");
                return null;
            }

            bool checkGrid(String[,] s)
            {
                for (int i = 0; i < s.GetLength(0); i++)
                {
                    for (int j = 0; j < s.GetLength(1); j++)
                    {
                        if (i == 0 || j == 0 || i == s.GetLength(0) - 1 || j == s.GetLength(1) - 1)
                        {
                            if (s[i, j] != "W") return false;
                        }
                    }
                }
                return true;
            }
        }

        public void Update()
        {
            if(shouldContinue)
            {

            }
        }

        public void SetPause()
        {
            this.shouldContinue = false;
        }
    }
}
