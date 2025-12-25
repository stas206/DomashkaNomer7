using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject.item
{
    internal class Armor : Item
    {
        private bool isMageArmor;

        private bool isWarriorArmor;

        private bool onHead;

        private bool onBody;

        private bool onHands;

        private bool onLegs;

        private bool onBoots;

        private int defence;

        private int health;

        public bool IsMageArmor
        {
            get
            { 
                return isMageArmor;
            }
        }

        public bool IsWarriorArmor
        {
            get
            {
                return isWarriorArmor;
            }
        }

        public bool OnHead
        {
            get 
            { 
                return onHead; 
            }
        }

        public bool OnBody
        {
            get
            {
                return onBody;
            }
        }

        public bool OnHands
        {
            get
            {
                return onHands;
            }
        }

        public bool OnLegs
        {
            get
            {
                return onLegs;
            }
        }

        public bool OnBoots
        {
            get
            {
                return onBoots;
            }
        }

        public int Defence
        {
            get
            {
                return defence;
            }
        }

        public int Health
        {
            get
            {
                return health;
            }
        }

        public Armor(int maxStack, string name, string description, bool onHead, bool onBody, bool onHands, bool onLegs, bool onBoots, bool isMageArmor, bool isWarriorArmor, int defence, int health) : base(maxStack, name, description)
        {
            this.onHead = onHead;
            this.onBody = onBody;
            this.onHands = onHands;
            this.onLegs = onLegs;
            this.onBoots = onBoots;
            this.isMageArmor = isMageArmor;
            this.isWarriorArmor = isWarriorArmor;
            this.defence = defence;
            this.health = health;
        }

        //public void Use(Player player, Enemy target = null)
        //{
        //    player.Defence += defence;

        //    if (health > 0)
        //    {
        //        player.Health += health;
        //    }
        //}

        public void GetInfo()
        {
            Console.WriteLine($"{name} : {description}");
        }
    }
}
