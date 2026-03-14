using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpmodul3_103082400023
{
    internal class DoorMachine
    {
        string state;
        public DoorMachine()
        {
            state = "terkuncci";
        }
        public void bukaPintu()
        {
            if(state == "terkunci")
            {
                state = "terbuka";
                Console.WriteLine("Pintu Tidak dikunci");
            }
        }
        public void kunciPintu()
        {
            if (state == "terbuka")
            {
                state = "Terkunci";
                Console.WriteLine("Pintu terkunci");
            }
        }
    }
}
