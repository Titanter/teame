using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public class Caterpillar
    {
        public Queue<Point> points;
        public Direction Direction { get; set; }
        public Grid grid;
        public IEnumerable<Point> Points;
        public event SelfCollision SelfCollision; 
        private Point frontElement;
        public bool UpdateDirection = false;
        public Caterpillar(IEnumerable<Point> Points, Grid grid)
        {
            this.points = new Queue<Point>();
            foreach (Point point in Points)
            {
                this.points.Enqueue(point);
            }
            this.Direction = Direction.UP;
            this.grid = grid;
            this.Points = Points;
            this.frontElement = this.points.Last();
        }

        public void ChangeDirection(Direction change)
        {
            if (change.Equals(Direction.UP)){
                if (!Direction.Equals(Direction.DOWN))
                {
                    Direction = change;
                }
            }
            else if (change.Equals(Direction.DOWN))
            {
                if (!Direction.Equals(Direction.UP))
                {
                    Direction = change;
                }
            }
            else if (change.Equals(Direction.LEFT))
            {
                if (!Direction.Equals(Direction.RIGHT))
                {
                    Direction = change;
                }
            }
            else if (change.Equals(Direction.RIGHT))
            {
                if (!Direction.Equals(Direction.LEFT))
                {
                    Direction = change;
                }
            }
        }

        public void Update()
        {
            this.UpdateDirection = false;
            Point newFront;
            Point front = points.Last();

            if (Direction.Equals(Direction.UP))
            {
                newFront = new Point(front.x, front.y + 1);
            }else if (Direction.Equals(Direction.DOWN))
            {
                newFront = new Point(front.x, front.y - 1);
            }
            else if (Direction.Equals(Direction.LEFT))
            {
                newFront = new Point(front.x - 1, front.y);
            }
            else
            {
                newFront = new Point(front.x + 1, front.y);
            }

            
            points.Dequeue();

            if (this.checkSelfCollision(newFront))
            {
                Console.WriteLine("self "+newFront);
                SelfCollision();
                return;
            }
            points.Enqueue(newFront);
            this.frontElement = newFront;

            if (this.checkExtCollision())
            {
                Console.WriteLine(Direction+"ext" + newFront);
                grid.grid[this.frontElement.x, this.frontElement.y].Collide(this);
            }

        }

        private bool checkExtCollision()
        {
            return grid.grid[this.frontElement.x, this.frontElement.y] is ICollidable;
        }

        private bool checkSelfCollision(Point newFront)
        {
            return this.Contains(newFront);
        }
        public bool Contains(Point p)
        {
            return points.Contains(p);
        }

        public void Die()
        {
            Console.WriteLine("ded");
            Reset();
        }

        public void Reset()
        {
            points.Clear();
            foreach (Point point in Points)
            {
                this.points.Enqueue(point);
            }
            this.Direction = Direction.UP;
            this.frontElement = this.points.Last();
        }
        public void Shrink(int change)
        {
            if (this.points.Count() == 1) return;
            int count = 0;
            while (count < change)
            {
                points.Dequeue();
                count++;
                this.frontElement = points.Last();
            }
        }

        public void Grow(int change)
        {
            int count = 0;
            while (count < change)
            {
                Point newFront = new Point(0, 0);
                if (Direction.Equals(Direction.UP))
                {
                    newFront = new Point(frontElement.x, frontElement.y + 1);
                }
                else if (Direction.Equals(Direction.DOWN))
                {
                    newFront = new Point(frontElement.x, frontElement.y - 1);
                }
                else if (Direction.Equals(Direction.LEFT))
                {
                    newFront = new Point(frontElement.x - 1, frontElement.y);
                }
                else if (Direction.Equals(Direction.RIGHT))
                {
                    newFront = new Point(frontElement.x + 1, frontElement.y);
                }

                if (this.grid.grid[newFront.x, newFront.y] is Wall)
                {
                    if(this.Direction != Direction.LEFT && !(this.grid.grid[frontElement.x-1, frontElement.y] is Wall) && !this.Contains(new Point(frontElement.x-1, frontElement.y)))
                    {
                        newFront = new Point(frontElement.x - 1, frontElement.y);
                        Console.WriteLine("changing to left");
                        this.Direction = Direction.LEFT;
                        Console.WriteLine("test " + Direction);
                        this.UpdateDirection = true;
                    }
                    else if (this.Direction != Direction.RIGHT && !(this.grid.grid[frontElement.x+1, frontElement.y] is Wall) && !this.Contains(new Point(frontElement.x+1, frontElement.y)))
                    {
                        newFront = new Point(frontElement.x + 1, frontElement.y);
                        Console.WriteLine("changing to right");
                        this.Direction = Direction.RIGHT;
                        Console.WriteLine("test " + Direction);
                        this.UpdateDirection = true;
                    }
                    else if (this.Direction != Direction.DOWN && !(this.grid.grid[frontElement.x, frontElement.y-1] is Wall) && !this.Contains(new Point(frontElement.x, frontElement.y-1)))
                    {
                        newFront = new Point(frontElement.x, frontElement.y - 1);
                        Console.WriteLine("changing to down");
                        this.Direction = Direction.DOWN;
                        Console.WriteLine("test " + Direction);
                        this.UpdateDirection = true;
                    }
                    else if (this.Direction != Direction.UP && !(this.grid.grid[frontElement.x, frontElement.y+1] is Wall) && !this.Contains(new Point(frontElement.x, frontElement.y+1)))
                    {
                        newFront = new Point(frontElement.x, frontElement.y + 1);
                        Console.WriteLine("changing to up");
                        this.Direction = Direction.UP;
                        Console.WriteLine("test " + Direction);
                        this.UpdateDirection = true;
                    }
                }
                points.Enqueue(newFront);
                this.frontElement = newFront;
                count++;
            }
            this.checkExtCollision();
        }

        public override string ToString()
        {
            String s = "";
            foreach (Point p in points)
            {
                s += p + "\n";
            }
            return s;
        }

    }
}
