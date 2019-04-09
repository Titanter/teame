using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public delegate void ExternalCollision(ICollidable c);
    public delegate void SelfCollision();
    public delegate void OutOfLives();

    public class GameState
    {
        public static void Main(String[] args)
        {
            GameState g = GameState.Load("sampleGrid.txt");

            //g.addOneToken();
            Caterpillar c = g.Caterpillar;

            //Test movement and collision
            Console.WriteLine(g);
            c.Update();
            Console.WriteLine(g);
            c.Grow(1);
            Console.WriteLine(g);
            c.ChangeDirection(Direction.LEFT);
            Console.WriteLine(g);
            c.Update();
            Console.WriteLine(g);
            c.Update();
            Console.WriteLine(g);
            
            //Test  shrinking
            c.Shrink(1);
            Console.WriteLine(g);

            c.Update();
            Console.WriteLine(g);
            c.Update();
            Console.WriteLine(g);
            c.Update();
            Console.WriteLine(g);

            //Test growing
            c.Grow(1);
            Console.WriteLine(g);
            c.Grow(1);
            Console.WriteLine(g);
            c.Grow(1);
            Console.WriteLine(g);
            c.Grow(1);
            Console.WriteLine(g);
            c.Grow(1);
            Console.WriteLine(g);
            c.Grow(1);
            Console.WriteLine(g);
            c.Grow(1);
            Console.WriteLine(g);

            //Test self collision
            c.ChangeDirection(Direction.RIGHT);
            c.Update();
            Console.WriteLine(g);
            c.Grow(1);
            Console.WriteLine(g);
            c.ChangeDirection(Direction.DOWN);
            c.Update();
            Console.WriteLine(g);
            c.ChangeDirection(Direction.LEFT);
            c.Update();
            Console.WriteLine(g);
            c.ChangeDirection(Direction.UP);
            c.Update();
            Console.WriteLine(g);

            Console.WriteLine(c);
            //Test grower
            g.Grid.insertTokenAtPoint(5, 7, 0);
            c.Update();
            Console.WriteLine(g);
            c.Update();
            Console.WriteLine(g);
        }

        public Caterpillar Caterpillar { get; private set; }
        public Grid Grid { get; private set; }
        public ScoreAndLives ScoreAndLives { get; private set; }
        private bool shouldContinue = true;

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
                Queue<Point> q = new Queue<Point>();
                q.Enqueue(new Point(g.grid.GetLength(0)/2, g.grid.GetLength(1)/2));
                Caterpillar c = new Caterpillar(q, g);
                ScoreAndLives sl = new ScoreAndLives(5);
                GameState gs = new GameState(g, c, sl);

                g.AddEventListeners(sl);

                c.SelfCollision += sl.CaterpillarDies;
                c.SelfCollision += gs.Reset;
                c.SelfCollision += c.Die;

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

        public void Reset()
        {

        }
        public void Update()
        {
            if(shouldContinue)
            {
                Caterpillar.Update();
            }
        }

        public void SetPause()
        {
            this.shouldContinue = false;
        }

        public override String ToString()
        {
            String s = "";
            s += "Lives: " + ScoreAndLives.Lives + "\n";
            s += "Score: " + ScoreAndLives.Score + "\n";
            for (int i = Grid.grid.GetLength(1) -1; i >= 0 ; i--)
            {
                for (int j = 0; j < Grid.grid.GetLength(0); j++)
                {
                    if (Caterpillar.Contains(new Point(j, i)))
                    {
                        if (Caterpillar.points.Last().Equals(new Point(j, i))) s += "H";
                        else s += "C";
                    }
                    else if (Grid[j, i] is Wall)
                    {
                        s += "W";
                    }
                    else if (Grid[j, i] is CaterpillarGrower)
                    {
                        s += "+";
                    }
                    else if (Grid[j, i] is CaterpillarShrinker)
                    {
                        s += "-";
                    } else
                    {
                        s += " ";
                    }
                }
                s += "\n";
            }
            return s;
        }
    }
}
