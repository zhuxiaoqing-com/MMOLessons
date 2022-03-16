
using System.Net;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class MapHelper
    {
        public static void WrapSprite(Sprite sprite){
            sprite.AddComponent<NetworkIdentity>();
            sprite.GetComponent<NetworkIdentity>().OnSpawned();

            // 组件
            sprite.AddComponent<Level>();
            sprite.AddComponent<Mana>();
            sprite.AddComponent<Health>();
            //sprite.AddComponent<CombatComponent>();
            sprite.Start();

            // 属性
            sprite.GetComponent<Mana>().canRecover = false;
            sprite.GetComponent<Health>().canRecover = false;
            sprite.level = sprite.GetComponent<Level>();
			sprite.mana = sprite.GetComponent<Mana>();
			sprite.health = sprite.GetComponent<Health>();
			sprite.identity = sprite.GetComponent<NetworkIdentity>();
            sprite.netId = sprite.identity.netId;
            //sprite.combat = sprite.GetComponent<CombatComponent>();
            //sprite.AddComponent<CharacterMoveComponent>();
        }

    }
}