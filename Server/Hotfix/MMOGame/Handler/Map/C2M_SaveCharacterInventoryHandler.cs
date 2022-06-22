using System;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class SaveCharacterInventoryHandler : AMActorLocationRpcHandler<Unit, SaveInventory_C2M, SaveInventory_M2C>
	{
		protected override async ETTask Run(Unit unit, SaveInventory_C2M request, SaveInventory_M2C response, Action reply)
		{
            Scene scene = unit.DomainScene();
            DBComponent db = NetMgr.db(scene);

            // 查询inventory
            List<InventoryInfo> inventorys = await db.QueryJson<InventoryInfo>($"{{_id:{request.CharaId}}}");
            InventoryInfo inventory = inventorys[0] as InventoryInfo;

            // 更新数据
            inventory.Items = request.Items.ToArray();

            // 保存数据
            await db.Save(inventory);

            reply();
			await ETTask.CompletedTask;
        }
	}
}