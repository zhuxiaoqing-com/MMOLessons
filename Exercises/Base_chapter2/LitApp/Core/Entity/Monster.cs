using System.Collections.Generic;
using System;
namespace Core{
    public abstract class Entity
    {
        public static List<Entity> entities = new List<Entity>();
        public Entity()
        {
            entities.Add(this);
        }
        public abstract void Atk();
    }
    public abstract class Monster:Entity
    {
        public new static List<Entity> entities = new List<Entity>();
        public Monster()
        {
            entities.Add(this);
        }
    }
    public class People:Entity
    {
        public new static List<Entity> entities = new List<Entity>();
        public People()
        {
            entities.Add(this);
        }
        public override void Atk()
        {
            Console.WriteLine("人类攻击");
        }
    }

    public class Boss : Monster
    {
        public override void Atk()
        {
            Console.WriteLine("Boss攻击");
        }
    }
    public class Elite : Monster
    {
        public override void Atk()
        {
            Console.WriteLine("精英攻击");
        }
    }
}