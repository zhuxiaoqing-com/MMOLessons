using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_CreateUnitsHandler : AMHandler<CreateUnits_M2C>
	{
		protected override async ETVoid Run(Session session, CreateUnits_M2C message)
		{	
			UnitComponent unitComponent = Game.Scene.GetComponent<UnitComponent>();

			foreach (UnitInfo unitInfo in message.Units)
			{
				// 如果是已经存在的角色，跳过
				if (unitComponent.Get(unitInfo.UnitId) != null) continue;
				
				// 获取角色信息
				CharacterMessage_G2C charaMessage = (CharacterMessage_G2C)await NetMgr.Gate.Call(
					new GetCharacter_C2G(){
						UserId = unitInfo.UserId,
						CharaId = unitInfo.CharaId
					}
				);

				CharacterInfo chara = GateHelper.CharacterByData(charaMessage.Character);
				GameObject go = Manager.RPG.CreateNetPlayer((CharacterInfo)chara);
				
				Unit unit = UnitFactory.Create(unitInfo.UnitId,go);
				// Unit获得UserId
				unit.UserId = unitInfo.UserId;
				// Player获得UnitId
				go.GetComponent<Player>().UnitId = unit.Id;

				// 调用本地角色进入场景方法
				if(NetMgr.MyUser.GamerId == unitInfo.UserId){
					UnitComponent.Instance.MyUnit = unit;
					Manager.RPG.LocalPlayerToScene(go);
				}else{
					Manager.RPG.OthersToScene(go);
				}

			}
			
			await ETTask.CompletedTask;
		}
	}
}
