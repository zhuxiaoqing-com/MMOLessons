using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_CreateUnitsHandler : AMHandler<CreateUnits_M2C>
	{
		protected override async ETTask Run(Session session, CreateUnits_M2C message)
		{	
			UnitComponent unitComponent = NetMgr.zoneScene.GetComponent<UnitComponent>();

			foreach (Unit_Info unitInfo in message.Units)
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

				CharacterInfo chara = GateHelper.CharacterFromMessage(charaMessage.Character);
				
				GameObject go = Mgr.RPG.CreateNetPlayer(chara,unitInfo.UnitId,(uint)unitInfo.NetId);
				Unit unit = UnitFactory.Create(NetMgr.zoneScene,unitInfo,go);
				unit.UserId = unitInfo.UserId;

				// 调用本地角色进入场景方法
				UserComponent userComponent =  NetMgr.zoneScene.GetComponent<UserComponent>();
				Log.Info($"local userId:---------{userComponent.MyId}");
				
				if(userComponent.MyId == unitInfo.UserId){
					UnitComponent.Instance.MyUnit = unit;
					Mgr.RPG.LocalPlayerToScene(go);
				}else{
					unit.AddComponent<CharacterMoveComponent>();
					Mgr.RPG.OtherPlayersToScene(go);
				}

			}
			
			await ETTask.CompletedTask;
		}
	}
}
