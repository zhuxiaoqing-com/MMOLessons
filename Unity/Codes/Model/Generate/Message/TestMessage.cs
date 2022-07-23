using ET;
using ProtoBuf;
using System.Collections.Generic;
namespace ET
{
	[ResponseType(nameof(TestMessage_S2C))]
	[Message(TestOpcode.TestMessage_C2S)]
	[ProtoContract]
	public partial class TestMessage_C2S: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Info { get; set; }

	}

	[Message(TestOpcode.TestMessage_S2C)]
	[ProtoContract]
	public partial class TestMessage_S2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(TestCharacter_G2C))]
	[Message(TestOpcode.TestGetCharacter_C2G)]
	[ProtoContract]
	public partial class TestGetCharacter_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long CharaId { get; set; }

	}

	[Message(TestOpcode.TestCharacter_G2C)]
	[ProtoContract]
	public partial class TestCharacter_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public CharacterInfo Character { get; set; }

	}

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

	[Message(TestOpcode.CharacterInfo)]
	[ProtoContract]
	public partial class CharacterInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long CharaId { get; set; }

		[ProtoMember(3)]
		public string Name { get; set; }

		[ProtoMember(4)]
		public string Sex { get; set; }

		[ProtoMember(5)]
		public string Class { get; set; }

		[ProtoMember(6)]
		public string Race { get; set; }

		[ProtoMember(7)]
		public int Level { get; set; }

		[ProtoMember(8)]
		public long Experience { get; set; }

		[ProtoMember(9)]
		public int Money { get; set; }

		[ProtoMember(10)]
		public int Mail { get; set; }

		[ProtoMember(11)]
		public string Title { get; set; }

		[ProtoMember(12)]
		public long Map { get; set; }

		[ProtoMember(13)]
		public long Region { get; set; }

		[ProtoMember(14)]
		public float X { get; set; }

		[ProtoMember(15)]
		public float Y { get; set; }

		[ProtoMember(16)]
		public float Z { get; set; }

		[ProtoMember(17)]
		public int Index { get; set; }

		[ProtoMember(18)]
		public List<ItemInfo> Equipments = new List<ItemInfo>();

	}

	[Message(TestOpcode.ItemInfo)]
	[ProtoContract]
	public partial class ItemInfo: Object
	{
		[ProtoMember(1)]
		public int ItemID { get; set; }

		[ProtoMember(2)]
		public string CatType { get; set; }

		[ProtoMember(3)]
		public string Name { get; set; }

		[ProtoMember(4)]
		public int Endurance { get; set; }

		[ProtoMember(5)]
		public int Strength { get; set; }

		[ProtoMember(6)]
		public int Intellect { get; set; }

		[ProtoMember(7)]
		public int Agility { get; set; }

		[ProtoMember(8)]
		public int Amount { get; set; }

	}

}