using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_CreateMapSpritesHandler : AMHandler<CreateSprites_M2C>
	{
		protected override void Run(Session session, CreateSprites_M2C message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, CreateSprites_M2C message)
		{	
			if (message.SpriteInfos.Count <= 0) return;
			foreach (ET.SpriteInfo spriteData in message.SpriteInfos)
			{
				SpriteInfo spriteInfo = MapHelper.SpriteFromMessage(spriteData);
				GameObject go = Mgr.RPG.CreateNetSprite(spriteInfo.Class,spriteInfo);
				go.transform.SetParent(GlobalComponent.Instance.Unit);
			}
			
			await ETTask.CompletedTask;
		}
	}
}