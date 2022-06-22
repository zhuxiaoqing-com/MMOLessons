using System;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class SaveCharacterEquipmentHandler : AMActorLocationRpcHandler<Unit, SaveEquipment_C2M, SaveEquipment_M2C>
	{
		protected override async ETTask Run(Unit unit, SaveEquipment_C2M request, SaveEquipment_M2C response, Action reply)
		{
            Scene scene = unit.DomainScene();
            DBComponent db = NetMgr.db(scene);

            // 查询character
            List<CharacterInfo> characters = await db.QueryJson<CharacterInfo>($"{{UserId:{unit.UserId},_id:{request.CharaId}}}");
            CharacterInfo character = characters[0] as CharacterInfo;

            // 更新装备数据
            character.Equipments = request.Equipments.ToArray();

            // 存储数据
            await db.Save(character);

			reply();
			await ETTask.CompletedTask;
        }
	}
}