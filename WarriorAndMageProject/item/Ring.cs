using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject.item
{
    internal class Ring : Jewerly
    {
        private bool isMageRing;

        private bool isWarriorRing;

        private int mana;

        private int rage;

        public bool IsMageRing
        {
            get 
            { 
                return isMageRing; 
            }
        }

        public bool IsWarriorRing
        {
            get
            {
                return isWarriorRing;
            }
        }

        public int Mana
        {
            get
            {
                return mana;
            }
        }

        public int Rage
        {
            get
            {
                return rage;
            }
        }

        public Ring(int maxStack, string name, string description, int mana, int rage, bool isMageRing, bool isWarriorRing) : base(maxStack, name, description)
        {
            this.mana = mana;
            this.rage = rage;
            this.isMageRing = isMageRing;
            this.isWarriorRing = isWarriorRing;
        }

        public void GetInfo()
        {
            Console.WriteLine($"{name} : {description}");
        }
    }
}
