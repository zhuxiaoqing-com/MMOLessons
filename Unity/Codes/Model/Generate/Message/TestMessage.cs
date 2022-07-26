using ET;
using ProtoBuf;
using System.Collections.Generic;
namespace ET
{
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
		public List<int> Ks = new List<int>();

		[ProtoMember(8)]
		public List<long> Vs = new List<long>();

		[ProtoMember(9)]
		public int ConfigId { get; set; }

		[ProtoMember(10)]
		public int NetId { get; set; }

		[ProtoMember(11)]
		public int MapId { get; set; }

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

	[Message(TestOpcode.UserInfo)]
	[ProtoContract]
	public partial class UserInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

	}

}