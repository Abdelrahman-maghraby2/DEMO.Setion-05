using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEMO.interface_example_02
{
    internal interface IMoveOnGround
    {
        public void Forward();
        public void Backward();
        public void Left();
        public void Right();
    }
}
