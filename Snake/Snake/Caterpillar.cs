using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    class Caterpillar
    {
        Queue<Point> points;
        public Direction Direction { get; set; }
        Grid grid;
        IEnumerable<Point> Points;
        public event SelfCollision SelfCollision; //?
        Point frontElement;

        public Caterpillar(IEnumerable<Point> Points, Grid grid)
        {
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
            Point newFront = new Point(0, 0);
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
            else if (Direction.Equals(Direction.RIGHT))
            {
                newFront = new Point(front.x + 1, front.y);
            }

            points.Dequeue();
            points.Enqueue(newFront);
            frontElement = newFront;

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
            }
            //add collision check?
        }

    }
}
