using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_CreateUnitsHandler : AMHandler<CreateUnits_M2C>
	{
		protected override void Run(Session session, CreateUnits_M2C message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, CreateUnits_M2C message)
		{	
			// 将unit添加到地图房间
			foreach (Unit_Info unitInfo in message.Units)
			{
				Room room = NetMgr.roomMgr.GetMapRoom(unitInfo.MapId); 
				
				// 如果是已经存在的角色，跳过
				if (room.Get(unitInfo.UnitId) != null) continue;
				
				// 获取角色信息
				CharacterMessage_G2C charaMessage = (CharacterMessage_G2C)await NetMgr.Gate.Call(
					new GetCharacter_C2G(){
						UserId = unitInfo.UserId,
						CharaId = unitInfo.CharaId
					}
				);

				CharacterInfo chara = GateHelper.CharacterFromMessage(charaMessage.Character);
				
				GameObject go = Mgr.RPG.CreateNetPlayer(chara,unitInfo.UnitId,(uint)unitInfo.NetId);
				Unit unit = UnitFactory.Create(room,unitInfo,go);
				unit.UserId = unitInfo.UserId;
				unit.GameObject = go;
				go.transform.SetParent(GlobalComponent.Instance.Unit);

				// 调用非本地角色进入场景方法
				Mgr.RPG.OtherPlayersToScene(go,new Vector3(unitInfo.X,unitInfo.Y,unitInfo.Z));
				
				// !>>> 添加到房间，房间同步也将开始
				room.Add(unit);
				Log.Info("----------------->>>other");

				unit.AddComponent<MoveComponent>();
				unit.AddComponent<NumericComponent>();
			}
			
			await ETTask.CompletedTask;
		}
	}
}
