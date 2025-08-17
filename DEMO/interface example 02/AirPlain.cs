using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEMO.interface_example_02
{
    internal class AirPlain : Vehicle, IMoveOnAir, IMov8eOnGround
    {
        public void Backward()
        {
            Console.WriteLine("move airplain backword");
        }

        public void Forward()
        {
            Console.WriteLine("move airplain forkword");

        }

        public void Left()
        {
            Console.WriteLine("move airplain left");

        }

        public void Right()
        {
            Console.WriteLine("move airplain right");
        }
    }
}
