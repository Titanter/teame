using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public interface ICollidable
    {
        int Points { get; set; }
        int NumLivesGained { get; set; }
        int NumNewTokens { get; set; }
        event ExternalCollision collision;

        void Collide(Caterpillar c);
    }
}
