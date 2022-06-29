using System;
using System.Collections.Generic;
using UnityEngine;
using MMOGame;
namespace Mirror
{ 
    public interface IRPGManager
    {
        void FindUnitPrefabs(GameObject[] prefabs);
        
    }
    public interface IMMOManager
    {
        long CharaId{get;set;}

        GameObject[] FindUnitPrefabs();
    }
}