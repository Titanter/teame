using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    class Wall : ICollidable
    {
        public int Points { get; set; } = 0;
        public int NumLivesGained { get; set; } = -1;
        public int NumNewTokens { get; set; } = 0;

        public event ExternalCollision collision;

        public void Collide(Caterpillar c)
        {
            Console.WriteLine("collide");
            this.collision(this);
            c.Die();
        }
    }
}
