using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LV2_RPPOON
{
    public class Die
    {
        private int numberOfSides;
        private RandomGenerator instance;
        public int NumberOfSides { get { return numberOfSides; } }

        public Die(int numberOfSides)
        {
            this.numberOfSides = numberOfSides;
            this.instance = RandomGenerator.GetInstance();
        }

        public int Roll()
        {
            int rolledNumber = instance.NextInt(1, numberOfSides + 1);
            return rolledNumber;
        }
    }
}
