using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal abstract class Player : Character
    {
        private int playerLevel;
        private int currentExperience;
        private const int baseRequiredExperience = 100;
        private int endurance;
        private const int enduranceMultiplier = 5;
        private int defence;
        private EquipmentManager equipmentManager;

        private Inventory inventory;

        public int PlayerLevel
        {
            get
            {
                return playerLevel;
            }
        }

        public int CurrentExperience
        { 
            get
            {
                return currentExperience;
            } 
        }

        public int Defence
        {
            get
            {
                return defence;
            }
            set
            {
                defence = value;
            }
        }

        public EquipmentManager EquipmentManager
        {
            get
            {
                return equipmentManager;
            }
            private set
            {
                equipmentManager = value;
            }
        }
        protected Player(int maxHealth, int baseDamage, int endurance, string name, Inventory inventory, int defence) : base(maxHealth, baseDamage, name)
        {
            this.endurance = endurance;
            this.maxHealth = maxHealth + enduranceMultiplier * endurance;
            playerLevel = 1;
            currentExperience = 0;
            this.inventory = inventory;
            this.defence = defence;
            this.EquipmentManager = new EquipmentManager();
        }

        public Player(int maxHealth, int baseDamage, string name, Inventory inventory, int defence) : base(maxHealth, baseDamage, name)
        {
        }

        public override void ApplyDamage(int damage)
        {
            damage = damage - defence;
            base.ApplyDamage(damage);
        }

        public void Healing(int additiveHealthPoints)
        {
            health = Math.Min(health + additiveHealthPoints, maxHealth);
        }
    }
}
