using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_CreateMapSpritesHandler : AMHandler<CreateSprites_M2C>
	{
		protected override async ETTask Run(Session session, CreateSprites_M2C message)
		{	
			UnitComponent unitComponent = NetMgr.zoneScene.GetComponent<UnitComponent>();

			if (message.SpriteInfos.Count <= 0) return;
			foreach (ET.SpriteInfo spriteData in message.SpriteInfos)
			{
				SpriteInfo spriteInfo = MapHelper.SpriteFromMessage(spriteData);
				GameObject go = Mgr.RPG.CreateNetSprite(spriteInfo.Class,spriteInfo);
			}
			
			await ETTask.CompletedTask;
		}
	}
}