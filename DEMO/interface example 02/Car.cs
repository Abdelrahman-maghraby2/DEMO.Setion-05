using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEMO.interface_example_02
{
    internal class Car : Vehicle, IMoveOnGround
    {

        public void Backward()
        {
            Console.WriteLine("move car backword");
        }

        public void Forward()
        {
            Console.WriteLine("move car forkword");

        }

        public void Left()
        {
            Console.WriteLine("move car left");

        }

        public void Right()
        {
            Console.WriteLine("move car right");
        }
    }
}
