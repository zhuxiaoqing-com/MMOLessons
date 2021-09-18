using ET;
using ProtoBuf;
using System.Collections.Generic;
namespace ET
{
	[ResponseType(typeof(TestMessage_S2C))]
	[Message(TestOpcode.TestMessage_C2S)]
	[ProtoContract]
	public partial class TestMessage_C2S: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Info { get; set; }

		[ProtoMember(2)]
		public byte[] Route { get; set; }

		[ProtoMember(3)]
		public List<PhoneNumber> Phones = new List<PhoneNumber>();

		[ProtoMember(4)]
		public IDictionary<string, string> Attributes { get; set; }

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

	[Message(TestOpcode.PhoneNumber)]
	[ProtoContract]
	public partial class PhoneNumber: Object
	{
		[ProtoMember(1)]
		public string Number { get; set; }

		[ProtoMember(2)]
		public PhoneType Type { get; set; }

	}

	[ProtoContract]
	public enum PhoneType: int
	{ MOBILE = 1, HOME = 2, WORK = 3, }

	[ResponseType(typeof(TestCharacter_G2C))]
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
		public TestCharacterMsg Character { get; set; }

	}

	[Message(TestOpcode.CharacterInfo)]
	[ProtoContract]
	public partial class CharacterInfo: Object
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

		[ProtoMember(3)]
		public int Zone { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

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
		public List<EquipInfo> Equipments = new List<EquipInfo>();

	}

	[Message(TestOpcode.EquipInfo)]
	[ProtoContract]
	public partial class EquipInfo: Object
	{
		[ProtoMember(1)]
		public int ItemId { get; set; }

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

	[Message(TestOpcode.GamerInfo)]
	[ProtoContract]
	public partial class GamerInfo: Object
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

	[Message(TestOpcode.Vector3Info)]
	[ProtoContract]
	public partial class Vector3Info: Object
	{
		[ProtoMember(1)]
		public float X { get; set; }

		[ProtoMember(2)]
		public float Y { get; set; }

		[ProtoMember(3)]
		public float Z { get; set; }

	}

	[ProtoContract]
	public enum StateInfo: ushort
	{ IDLE = 0, RUNNING = 1, AIRBORNE = 2, SWIMMING = 3, MOUNTED = 4, MOUNTED_AIRBORNE = 5, MOUNTED_SWIMMING = 6, DEAD = 7, }

	[Message(TestOpcode.TestCharacterMsg)]
	[ProtoContract]
	public partial class TestCharacterMsg: Object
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
		public List<EquipMsg> Equipments = new List<EquipMsg>();

	}

	[Message(TestOpcode.EquipMsg)]
	[ProtoContract]
	public partial class EquipMsg: Object
	{
		[ProtoMember(1)]
		public int ItemId { get; set; }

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
