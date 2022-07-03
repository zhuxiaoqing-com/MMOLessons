using System;
using UnityEngine;
using System.Collections.Generic;
namespace ET
{
    public partial class Entity:IAwake
    {
        public virtual void Start(){
        }

        public void childrenStart(){
            Entity[] list = GetComponents<Entity>();
            foreach(Entity child in list){
                child.Start();
            }
        }

        public K[] GetComponents<K>() where K : class 
		{
			List<K> list = new List<K>();
			foreach(Entity c in this.Components.Values){
				if (c is K) list.Add(c as K);
			}
			return list.ToArray();
		}
    }
}