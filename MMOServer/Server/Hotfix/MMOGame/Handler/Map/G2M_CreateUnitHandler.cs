using System;
using UnityEngine;

using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class CreateUnitsHandler : AMActorRpcHandler<Scene, CreateUnit_G2M, CreateUnit_M2G>
	{
		protected override async ETTask Run(Scene scene, CreateUnit_G2M request, CreateUnit_M2G response, Action reply)
		{
			// 查询玩家角色信息中是否已有地图与位置坐标数据
			// ...

			Unit unit = EntityFactory.CreateWithId<Unit,int>(scene,IdGenerater.Instance.GenerateId(),request.MapId);
			unit.Position = new Vector3(-10, 0, -10);
			unit.GActorId = request.GActorId;
			unit.CActorId = request.CActorId;
			unit.UserId = request.UserId;

			// unit添加unit状态组件与角色移动组件
			// unit.AddComponent<UnitStateComponent>();
			// unit.AddComponent<CharacterMoveComponent>();
			// unit.AddComponent<NetworkIdentity>();
			
			// unit添加到UnitComponet，添加MailBoxComponent
			await unit.AddComponent<MailBoxComponent>().AddLocation();
			scene.GetComponent<UnitComponent>().Add(unit);
			

			// 创建地图房间的玩家,用UserID构建player
			Player player = EntityFactory.CreateWithId<Player>(scene,request.UserId);
			
			// 更新player的Unit信息
			player.UnitId = unit.Id;
			player.CharaId = request.CharaId;

			// 为player添加重要组件
			// player.AddComponent<Level>();
			// player.AddComponent<Mana>();
			// player.AddComponent<Health>();
			
			// player.AddComponent<PlayerSkillsComponent>();
			// player.AddComponent<CombatComponent>();

			// player.AddComponent<TimeInvokeComponent>();
			// player.AddComponent<PlayerBrainComponent>();

			// 将player添加到地图房间
			RoomComponent roomComponent = scene.GetComponent<RoomComponent>();
			Room room = roomComponent.GetMapRoom(1001); // 暂时用黎明镇的地图编号
			room.Add(unit); 

			// 更新unit的entity与room
			unit.player = player;
			unit.room = room;

			// 广播创建的units
			CreateUnits_M2C createUnits_M2C = new CreateUnits_M2C();
			MessageHelper.Broadcast(unit, createUnits_M2C);
			
			// 把周围的人通知给自己
			createUnits_M2C.Units.Clear();
			Unit[] units = scene.GetComponent<UnitComponent>().GetAll();
			foreach (Unit u in units)
			{
				UnitInfo unitInfo = new UnitInfo();
				unitInfo.X = u.Position.x;
				unitInfo.Y = u.Position.y;	
				unitInfo.Z = u.Position.z;
				unitInfo.UnitId = u.Id;
				unitInfo.UserId = u.UserId;
				unitInfo.CharaId = u.CharaId;
				createUnits_M2C.Units.Add(unitInfo);
			}
			MessageHelper.SendActor(unit.CActorId, createUnits_M2C);
			//room.Broadcast(createUnits_M2C);

			response.UnitId = unit.Id;
			response.InstanceId = unit.InstanceId;
			reply();
		}
	}
}