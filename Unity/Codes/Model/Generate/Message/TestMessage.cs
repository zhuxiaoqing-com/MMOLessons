using ET;
using ProtoBuf;
using System.Collections.Generic;
namespace ET
{
	[Message(TestOpcode.UnitOperation)]
	[ProtoContract]
	public partial class UnitOperation: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public float X { get; set; }

		[ProtoMember(2)]
		public float Y { get; set; }

		[ProtoMember(3)]
		public float Z { get; set; }

		[ProtoMember(4)]
		public float RotA { get; set; }

		[ProtoMember(5)]
		public float RotB { get; set; }

		[ProtoMember(6)]
		public float RotC { get; set; }

		[ProtoMember(7)]
		public float RotW { get; set; }

		[ProtoMember(8)]
		public float MoveSpeed { get; set; }

		[ProtoMember(9)]
		public MoveState MoveState { get; set; }

	}

	[Message(TestOpcode.UnitOperation_M2C)]
	[ProtoContract]
	public partial class UnitOperation_M2C: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public float X { get; set; }

		[ProtoMember(2)]
		public float Y { get; set; }

		[ProtoMember(3)]
		public float Z { get; set; }

		[ProtoMember(4)]
		public float RotA { get; set; }

		[ProtoMember(5)]
		public float RotB { get; set; }

		[ProtoMember(6)]
		public float RotC { get; set; }

		[ProtoMember(7)]
		public float RotW { get; set; }

		[ProtoMember(8)]
		public float MoveSpeed { get; set; }

		[ProtoMember(9)]
		public MoveState MoveState { get; set; }

		[ProtoMember(10)]
		public long UnitId { get; set; }

	}

	[ProtoContract]
	public enum MoveState: ushort
	{ IDLE = 0, RUNNING = 1, AIRBORNE = 2, SWIMMING = 3, JUMP = 4, SWIMMINGIDLE = 5, MOUNTED = 6, MOUNTED_AIRBORNE = 7, MOUNTED_SWIMMING = 8, DEAD = 9, }

	[Message(TestOpcode.Unit_Info)]
	[ProtoContract]
	public partial class Unit_Info: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

		[ProtoMember(3)]
		public long CharaId { get; set; }

		[ProtoMember(4)]
		public float X { get; set; }

		[ProtoMember(5)]
		public float Y { get; set; }

		[ProtoMember(6)]
		public float Z { get; set; }

		[ProtoMember(7)]
		public float RotA { get; set; }

		[ProtoMember(8)]
		public float RotB { get; set; }

		[ProtoMember(9)]
		public float RotC { get; set; }

		[ProtoMember(10)]
		public float RotW { get; set; }

		[ProtoMember(11)]
		public List<int> Ks = new List<int>();

		[ProtoMember(12)]
		public List<long> Vs = new List<long>();

		[ProtoMember(13)]
		public int ConfigId { get; set; }

		[ProtoMember(14)]
		public int NetId { get; set; }

		[ProtoMember(15)]
		public int MapId { get; set; }

	}

	[Message(TestOpcode.CharacterInfo)]
	[ProtoContract]
	public partial class CharacterInfo: Object
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public string Name { get; set; }

		[ProtoMember(3)]
		public long UserId { get; set; }

		[ProtoMember(4)]
		public int Zone { get; set; }

		[ProtoMember(5)]
		public string Sex { get; set; }

		[ProtoMember(6)]
		public string Class { get; set; }

		[ProtoMember(7)]
		public string Race { get; set; }

		[ProtoMember(8)]
		public int Level { get; set; }

		[ProtoMember(9)]
		public long Experience { get; set; }

		[ProtoMember(10)]
		public int Money { get; set; }

		[ProtoMember(11)]
		public int Mail { get; set; }

		[ProtoMember(12)]
		public string Title { get; set; }

		[ProtoMember(13)]
		public long Map { get; set; }

		[ProtoMember(14)]
		public long Region { get; set; }

		[ProtoMember(15)]
		public float X { get; set; }

		[ProtoMember(16)]
		public float Y { get; set; }

		[ProtoMember(17)]
		public float Z { get; set; }

		[ProtoMember(18)]
		public long SkillExperience { get; set; }

		[ProtoMember(19)]
		public int Health { get; set; }

		[ProtoMember(20)]
		public int Mana { get; set; }

		[ProtoMember(21)]
		public List<ItemInfo> Equipments = new List<ItemInfo>();

		[ProtoMember(22)]
		public InventoryInfo Inventory { get; set; }

		[ProtoMember(23)]
		public long UnitId { get; set; }

		[ProtoMember(24)]
		public int NetId { get; set; }

	}

	[Message(TestOpcode.ItemInfo)]
	[ProtoContract]
	public partial class ItemInfo: Object
	{
		[ProtoMember(1)]
		public int ItemId { get; set; }

		[ProtoMember(2)]
		public string ItemType { get; set; }

		[ProtoMember(3)]
		public string CatType { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

		[ProtoMember(5)]
		public int Durability { get; set; }

		[ProtoMember(6)]
		public int Amount { get; set; }

		[ProtoMember(7)]
		public int Index { get; set; }

		[ProtoMember(8)]
		public int Endurance { get; set; }

		[ProtoMember(9)]
		public int Strength { get; set; }

		[ProtoMember(10)]
		public int Intellect { get; set; }

		[ProtoMember(11)]
		public int Agility { get; set; }

		[ProtoMember(12)]
		public int Spirit { get; set; }

		[ProtoMember(13)]
		public int Health { get; set; }

		[ProtoMember(14)]
		public int Mana { get; set; }

		[ProtoMember(15)]
		public int Rage { get; set; }

		[ProtoMember(16)]
		public int Energy { get; set; }

		[ProtoMember(71)]
		public int Experience { get; set; }

	}

	[Message(TestOpcode.InventoryInfo)]
	[ProtoContract]
	public partial class InventoryInfo: Object
	{
		[ProtoMember(1)]
		public long CharaId { get; set; }

		[ProtoMember(2)]
		public int Gold { get; set; }

		[ProtoMember(3)]
		public int SlotNum { get; set; }

		[ProtoMember(4)]
		public List<ItemInfo> Items = new List<ItemInfo>();

	}

	[Message(TestOpcode.UserInfo)]
	[ProtoContract]
	public partial class UserInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(TestOpcode.SpriteInfo)]
	[ProtoContract]
	public partial class SpriteInfo: Object
	{
		[ProtoMember(1)]
		public string Class { get; set; }

		[ProtoMember(2)]
		public string Name { get; set; }

		[ProtoMember(3)]
		public string Type { get; set; }

		[ProtoMember(4)]
		public Vector3Info Position { get; set; }

		[ProtoMember(5)]
		public float Rotation { get; set; }

		[ProtoMember(6)]
		public int MapId { get; set; }

		[ProtoMember(7)]
		public int TaskId { get; set; }

		[ProtoMember(8)]
		public int BattleState { get; set; }

		[ProtoMember(9)]
		public long PickingsId { get; set; }

		[ProtoMember(10)]
		public int NetId { get; set; }

	}

}