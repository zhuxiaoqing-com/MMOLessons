using System;
using UnityEngine;
using System.Collections.Generic;
namespace ET
{
    public class Component: Entity,IAwake
    {
        public virtual void Start(){
        }

        public void childrenStart(){
            Component[] list = GetComponents<Component>();
            foreach(Component child in list){
                child.Start();
            }
        }

        public K[] GetComponents<K>() where K : class 
		{
			List<K> list = new List<K>();
			foreach(Component c in this.Components.Values){
				if (c is K) list.Add(c as K);
			}
			return list.ToArray();
		}
    }
}