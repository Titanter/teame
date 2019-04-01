using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    class Caterpillar
    {
        public Direction Direction { get; set; }
        public event SelfCollision SelfCollision;

        public void Die()
        {

        }

        public void Reset()
        {

        }
    }
}
