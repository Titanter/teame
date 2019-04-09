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
            
            if(this.checkSelfCollision(newFront)) return;

            points.Enqueue(newFront);
            this.frontElement = newFront;

            this.checkExtCollision();

        }

        private bool checkExtCollision()
        {
            if (grid.grid[this.frontElement.x, this.frontElement.y] is ICollidable)
            {
                grid.grid[this.frontElement.x, this.frontElement.y].Collide(this);
                return true;
            }
            return false;
        }

        private bool checkSelfCollision(Point newFront)
        {
            if (this.Contains(newFront))
            {
                SelfCollision();
                return true;
            }
            return false;
        }
        public bool Contains(Point p)
        {
            if (points.Contains(p))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Die()
        {
            //stop Update(), reduce life, etc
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

                points.Enqueue(newFront);
                this.frontElement = newFront;
                count++;
            }
            this.checkExtCollision();
            //add collision check?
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
