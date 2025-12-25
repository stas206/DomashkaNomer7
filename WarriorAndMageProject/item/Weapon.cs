using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject.item
{
    internal class Weapon : Item
    {
        private bool isMageWeapon;

        private bool isWarriorWeapon;

        private int baseDamage;

        private int strength;

        private int intelligence;

        public bool IsMageWeapon
        {
            get
            {
                return isMageWeapon;
            }
        }

        public bool IsWarriorWeapon
        {
            get
            {
                return isWarriorWeapon;
            }
        }

        public int BaseDamage
        {
            get { return baseDamage; }
        }

        public int Intelligence
        {
            get
            {
                return intelligence;
            }
        }

        public int Strength
        {
            get
            {
                return strength;
            }
        }

        public Weapon(int maxStack, string name, string description, int baseDamage, int strength, int intelligence, bool isWarriorWeapon, bool isMageWeapon) : base(maxStack, name, description)
        {
            this.baseDamage = baseDamage;
            this.strength = strength;
            this.intelligence = intelligence;
            this.isWarriorWeapon = isWarriorWeapon;
            this.isMageWeapon = isMageWeapon;
        }

        //public void Use(Player player, Enemy target = null)
        //{
        //    player.BaseDamage += baseDamage;

        //    if (strength > 0 && player is Warrior warrior)
        //    {
        //        warrior.AddStrength(strength);
        //    }

        //    if (intelligence > 0 && player is Mage mage)
        //    {
        //        mage.AddIntelligence(intelligence);
        //    }
        //}

        public void GetInfo()
        {
            Console.WriteLine($"{name} : {description}");
        }
    }
}
