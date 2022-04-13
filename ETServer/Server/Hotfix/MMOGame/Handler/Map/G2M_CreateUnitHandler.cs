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
			// 将unit添加到地图房间
			RoomManagerComponent roomComponent = scene.GetComponent<RoomManagerComponent>();
			Room room = roomComponent.GetMapRoom(7001); // 暂时用黎明镇的地图编号

			// 查询玩家角色信息中是否已有地图与位置坐标数据
			Unit unit = UnitFactory.Create(room,IdGenerater.Instance.GenerateId(),UnitType.Player);
			unit.Position = new Vector3(-10, 0, -10);
			unit.GActorId = request.GActorId;
			unit.CActorId = request.CActorId;
			unit.UserId = request.UserId;
			unit.CharaId = request.CharaId;

			// unit添加unit状态组件与角色移动组件
			unit.AddComponent<NetworkIdentity>();
			unit.GetComponent<NetworkIdentity>().OnSpawned();
			unit.AddComponent<CharacterMoveComponent>();

			// unit添加MailBoxComponent
			unit.AddComponent<MailBoxComponent>();
			await unit.AddLocation();

			// !>>> 添加到房间，房间同步也将开始
            room.Add(unit);
			
			// 创建地图房间的玩家,用UserID构建player
			PlayerComponent playerComponent = scene.GetComponent<PlayerComponent>();
			Player player = playerComponent.AddChildWithId<Player>(request.UserId);
			playerComponent.Add(player);
			
			// 更新player的Unit信息
			player.UnitId = unit.Id;
			player.Unit = unit;
			player.CharaId = request.CharaId;

			// 为player添加重要组件
			player.AddComponent<Level>();
			player.AddComponent<Health>();
			// 这里都用有蓝职业的怪，可以在怪物配置文件中加职业类型，就可以在这里判断决定是添加蓝，怒气，能量的不同组件
			player.AddComponent<Mana>();
			
			//player.AddComponent<PlayerSkillsComponent>();
			//player.AddComponent<CombatComponent>();

			player.AddComponent<TimeInvokeComponent>();
			//player.AddComponent<PlayerBrainComponent>();
			player.Start();
			
			// 更新unit的entity与room
			unit.player = player;
			unit.room = room;

			// 广播创建的units
			CreateUnits_M2C createUnits_M2C = new CreateUnits_M2C();
			Unit[] units = room.unitComponent.GetAll();
			foreach (Unit u in units)
			{
				NetworkIdentity identity = u.GetComponent<NetworkIdentity>();
				Unit_Info unitInfo = new Unit_Info();
				unitInfo.X = u.Position.x;
				unitInfo.Y = u.Position.y;	
				unitInfo.Z = u.Position.z;
				unitInfo.UnitId = u.Id;
				unitInfo.UserId = u.UserId;
				unitInfo.CharaId = u.CharaId;
				unitInfo.NetId = (int)identity.netId;
				unitInfo.MapId = 7001;
				createUnits_M2C.Units.Add(unitInfo);
			}
			MessageHelper.Broadcast(unit, createUnits_M2C);

			// 用于更新网关user的ActorId
			response.InstanceId = unit.InstanceId;
			response.UnitId = unit.Id;
			reply();

			await ETTask.CompletedTask;
		}
	}
}