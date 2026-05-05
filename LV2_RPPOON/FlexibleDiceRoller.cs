using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LV2_RPPOON
{
    public class FlexibleDiceRoller : IRoller, IDiceManager, ILogable
    {
        private List<Die> dice = new List<Die>();
        private List<int> resultForEachRoll = new List<int>();
        private ILogger logger;

        public FlexibleDiceRoller()
        {
            this.dice = new List<Die>();
            this.resultForEachRoll = new List<int>();
        }

        public void SetLogger(ILogger logger)
        {
            this.logger = logger;
        }

        public void InsertDie(Die die)
        {
            dice.Add(die);
        }

        public void RemoveAllDice()
        {
            this.dice.Clear();
            this.resultForEachRoll.Clear();
        }

        public void RollAllDice()
        {
            this.resultForEachRoll.Clear();
            foreach (Die die in dice)
            {
                this.resultForEachRoll.Add(die.Roll());
            }
        }

        public void LogRollingResults()
        {
            if (this.logger != null)
            {
                this.logger.Log(this);
            }
        }

        public string GetStringRepresentation()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Rezultati bacanja: ");

            for (int i = 0; i < resultForEachRoll.Count; i++)
            {
                sb.Append(resultForEachRoll[i]);
                if (i < resultForEachRoll.Count - 1) sb.Append(", ");
            }

            return sb.ToString();
        }

        public void RemoveDiceBySides(int sides)
        {
            dice.RemoveAll(d => d.NumberOfSides == sides);
            this.resultForEachRoll.Clear();
        }
    }
}
