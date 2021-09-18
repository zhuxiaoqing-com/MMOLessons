using System;
using System.Collections.Generic;
using ET;
using MongoDB.Driver;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
namespace MMOGame
{
    [ObjectSystem]
    public class MMOAwakeSystem : AwakeSystem<MMOComponent>
    {
        public override void Awake(MMOComponent self)
        {
            self.Start();
        }
    }
    
    public static class MMOComponentHelper
	{
		public static void Start(this MMOComponent self)
		{
			self.StartAsync().Coroutine();
        }

        private static async ETVoid StartAsync(this MMOComponent self)
		{
            // DBComponent组件练习
            DBComponent db = self.DomainScene().GetComponent<DBComponent>();

            // GlobalInfo数据对象查询
            List<GlobalInfo> infos = await db.QueryJson<GlobalInfo>("{'Type':'SkeletonWarriorEquip'}");
			foreach(GlobalInfo info in infos){
				Log.Info(info.ToJson());
			}

            // 创建一个角色数据对象保存到数据库
            // string json = "{ '_id' : NumberLong(281474976710770),'_t' : 'Character', 'X' : 0.0,'Y' : 0.0, 'Z' : 0.0, 'UserId' : NumberLong(101609861601), 'CharaId' : NumberLong(281474976710770), 'Name' : 'bbbb', 'Sex' : '', 'Class' : 'SkeletonWarrior','Level' : NumberInt(1), 'Experience' : NumberLong(1), 'Money' : NumberInt(0),'Mail' : NumberInt(0), 'Title' : '', 'Map' : NumberLong(1001), 'Region' : NumberLong(3), 'Equipments' : null}";
            // CharacterInfo sk = BsonSerializer.Deserialize<CharacterInfo>(json);
            // sk.Equipments = infos[0].Equipments;
            // //Log.Info(sk.ToJson());
            // // 保存角色数据，“_=”用于消除不await异步方法造成的编译器警告
            // _=db.Save<CharacterInfo>(sk);


            // Character数据对象查询,j2,j3两种写法都可以
            string j2  = $"{{'UserId':{(long)101609861601}}}";
            string j3 = @"{'UserId':101609861601}";
            List<CharacterInfo> charas = await db.QueryJson<CharacterInfo>(j3);
            foreach(CharacterInfo chara in charas){
				Log.Info(chara.ToJson());
			}
        }
		
	}
}