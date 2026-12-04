using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public abstract class GameObject
    {
        private static int _glob_id;

        private int _id;
        private  string _name;
        protected int _poz_x;
        protected int _poz_y;

        public int id => _id;
        public string name => _name;
        public int poz_x => _poz_x;
        public int poz_y => _poz_y;

        protected GameObject(string name, int poz_x, int poz_y)
        {
            _name = name;
            _id = _glob_id++;
            _poz_x = poz_x;
            _poz_y = poz_y;
        }
    }
    public abstract class Unit : GameObject
    {
        private float _hp;

        public float hp => _hp;
        protected Unit(string name, int poz_x, int poz_y, float hp) : base(name, poz_x, poz_y)
        {
            _hp = hp;
        }
        public virtual void ReceiveDamage(float damage)
        {
            if (damage >= 0)
            {
                _hp = Math.Max(0, _hp - damage);
            }
        }
        public bool IsAlive => _hp > 0;


    }
    public class Archer : Unit, IAttacker, IMoveable
    {
        private float _damage;

        public float damage => _damage;

        public Archer(string name, int poz_x, int poz_y, float hp,float damage) : base(name, poz_x, poz_y, hp)
        {
            _damage = damage;
        }

        void IAttacker.attack(Unit unit)
        {
            if (unit != null && unit.IsAlive)
            {
                unit.ReceiveDamage(damage);
            }
        }

        void IMoveable.Move(int x, int y)
        {
            _poz_x += x;
            _poz_y += y;
        }
    }

    public abstract class Building : GameObject
    {
        protected bool _isBuild;

        public bool isBuild => _isBuild;

        protected Building(string name, int x , int y): base(name, x,y)
        {
            _isBuild = false;
        }
    }
    public class Fort : Building, IAttacker
    {
        private float _damage;

        public float damage => _damage;
        public Fort(string name, int x, int y, float damage) : base(name, x, y)
        {
            _damage = damage;
            _isBuild = true;
        }

        void IAttacker.attack(Unit unit)
        {
            if (unit != null && unit.IsAlive)
            {
                unit.ReceiveDamage(_damage);
            }
        }
    }
    public class MobileHouse : Building, IMoveable
    {
        public MobileHouse(string name, int x, int y) : base(name, x, y)
        {
            _isBuild = true;
        }

        void IMoveable.Move(int x, int y)
        {
            _poz_x += x;
            _poz_y += y;
        }
    }



}
