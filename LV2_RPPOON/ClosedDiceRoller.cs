using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LV2_RPPOON
{
    public class ClosedDiceRoller : IRoller
    {
        private List<Die> dice = new List<Die>();
        private List<int> resultForEachRoll = new List<int>();

        // Konstruktor puni kockice odmah pri stvaranju
        public ClosedDiceRoller(int diceCount, int numberOfSides)
        {
            for (int i = 0; i < diceCount; i++)
            {
                this.dice.Add(new Die(numberOfSides));
            }
        }

        public void RollAllDice()
        {
            this.resultForEachRoll.Clear();
            foreach (Die die in dice)
            {
                this.resultForEachRoll.Add(die.Roll());
            }
        }
    }
}
