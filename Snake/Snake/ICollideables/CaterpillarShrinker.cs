using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public class CaterpillarShrinker : ICollidable
    {
        public int Points { get; set; } = 100;
        public int NumLivesGained { get; set; } = 0;
        public int NumNewTokens { get; set; } = 1;

        public event ExternalCollision collision;

        public void Collide(Caterpillar c)
        {
            c.Shrink(1);
            this.collision(this);
        }
    }
}
