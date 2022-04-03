using ET;
using ProtoBuf;
using System.Collections.Generic;
namespace ET
{
	[ResponseType(nameof(TestMessage_G2C))]
	[Message(OuterOpcode.TestMessage_C2G)]
	[ProtoContract]
	public partial class TestMessage_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Info { get; set; }

	}

	[Message(OuterOpcode.TestMessage_G2C)]
	[ProtoContract]
	public partial class TestMessage_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(TestMessage_R2C))]
	[Message(OuterOpcode.TestMessage_C2R)]
	[ProtoContract]
	public partial class TestMessage_C2R: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.TestMessage_R2C)]
	[ProtoContract]
	public partial class TestMessage_R2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(LoginGate_G2C))]
	[Message(OuterOpcode.LoginGate_C2G)]
	[ProtoContract]
	public partial class LoginGate_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

	}

	[Message(OuterOpcode.LoginGate_G2C)]
	[ProtoContract]
	public partial class LoginGate_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[ResponseType(nameof(Login_R2C))]
	[Message(OuterOpcode.Login_C2R)]
	[ProtoContract]
	public partial class Login_C2R: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

	}

	[Message(OuterOpcode.Login_R2C)]
	[ProtoContract]
	public partial class Login_R2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string Address { get; set; }

		[ProtoMember(2)]
		public long Key { get; set; }

		[ProtoMember(3)]
		public string GateApp { get; set; }

	}

	[Message(OuterOpcode.Logout_C2G)]
	[ProtoContract]
	public partial class Logout_C2G: Object, IMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.KickOutPlayer_R2C)]
	[ProtoContract]
	public partial class KickOutPlayer_R2C: Object, IMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(Register_R2C))]
	[Message(OuterOpcode.Register_C2R)]
	[ProtoContract]
	public partial class Register_C2R: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

		[ProtoMember(3)]
		public int Partition { get; set; }

	}

	[Message(OuterOpcode.Register_R2C)]
	[ProtoContract]
	public partial class Register_R2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(GetGamerInfo_G2C))]
	[Message(OuterOpcode.GetGamerInfo_C2G)]
	[ProtoContract]
	public partial class GetGamerInfo_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.GetGamerInfo_G2C)]
	[ProtoContract]
	public partial class GetGamerInfo_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string UserName { get; set; }

		[ProtoMember(2)]
		public long Phone { get; set; }

		[ProtoMember(3)]
		public string Email { get; set; }

		[ProtoMember(4)]
		public string Sex { get; set; }

		[ProtoMember(5)]
		public string Title { get; set; }

	}

	[ResponseType(nameof(SetGamerInfo_G2C))]
	[Message(OuterOpcode.SetGamerInfo_C2G)]
	[ProtoContract]
	public partial class SetGamerInfo_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long Phone { get; set; }

		[ProtoMember(2)]
		public string Email { get; set; }

		[ProtoMember(3)]
		public string Sex { get; set; }

		[ProtoMember(4)]
		public string Title { get; set; }

	}

	[Message(OuterOpcode.SetGamerInfo_G2C)]
	[ProtoContract]
	public partial class SetGamerInfo_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long Phone { get; set; }

		[ProtoMember(2)]
		public string Email { get; set; }

		[ProtoMember(3)]
		public string Sex { get; set; }

		[ProtoMember(4)]
		public string Title { get; set; }

	}

	[ResponseType(nameof(EnterMap_G2C))]
	[Message(OuterOpcode.EnterMap_C2G)]
	[ProtoContract]
	public partial class EnterMap_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long CharaId { get; set; }

		[ProtoMember(3)]
		public int MapId { get; set; }

	}

	[Message(OuterOpcode.EnterMap_G2C)]
	[ProtoContract]
	public partial class EnterMap_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int MapId { get; set; }

	}

	[ResponseType(nameof(ExitMap_M2C))]
	[Message(OuterOpcode.ExitMap_C2M)]
	[ProtoContract]
	public partial class ExitMap_C2M: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.ExitMap_M2C)]
	[ProtoContract]
	public partial class ExitMap_M2C: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.ExitMap_M2G)]
	[ProtoContract]
	public partial class ExitMap_M2G: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.CreateUnits_M2C)]
	[ProtoContract]
	public partial class CreateUnits_M2C: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public List<Unit_Info> Units = new List<Unit_Info>();

	}

	[Message(OuterOpcode.SelectTarget_C2M)]
	[ProtoContract]
	public partial class SelectTarget_C2M: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public int TargetNetId { get; set; }

	}

	[Message(OuterOpcode.SelectTarget_M2C)]
	[ProtoContract]
	public partial class SelectTarget_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int TargetNetId { get; set; }

	}

	[Message(OuterOpcode.CreateSprites_M2C)]
	[ProtoContract]
	public partial class CreateSprites_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public List<SpriteInfo> SpriteInfos = new List<SpriteInfo>();

	}

	[ResponseType(nameof(GetGamerInfo_InLobby_G2C))]
	[Message(OuterOpcode.GetGamerInfo_InLobby_C2G)]
	[ProtoContract]
	public partial class GetGamerInfo_InLobby_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.GetGamerInfo_InLobby_G2C)]
	[ProtoContract]
	public partial class GetGamerInfo_InLobby_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string NickName { get; set; }

		[ProtoMember(2)]
		public int Wins { get; set; }

		[ProtoMember(3)]
		public int Loses { get; set; }

		[ProtoMember(4)]
		public long Money { get; set; }

	}

	[ResponseType(nameof(CharacterMessage_G2C))]
	[Message(OuterOpcode.CreateNewCharacter_C2G)]
	[ProtoContract]
	public partial class CreateNewCharacter_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public string Class { get; set; }

		[ProtoMember(3)]
		public string Race { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

		[ProtoMember(5)]
		public int Index { get; set; }

		[ProtoMember(6)]
		public string Sex { get; set; }

		[ProtoMember(7)]
		public int Max { get; set; }

		[ProtoMember(8)]
		public float X { get; set; }

		[ProtoMember(9)]
		public float Y { get; set; }

		[ProtoMember(10)]
		public float Z { get; set; }

		[ProtoMember(11)]
		public string Region { get; set; }

	}

	[Message(OuterOpcode.CharacterMessage_G2C)]
	[ProtoContract]
	public partial class CharacterMessage_G2C: Object, IResponse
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

	[ResponseType(nameof(GetCharacters_G2C))]
	[Message(OuterOpcode.GetCharacters_C2G)]
	[ProtoContract]
	public partial class GetCharacters_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.GetCharacters_G2C)]
	[ProtoContract]
	public partial class GetCharacters_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<CharacterInfo> Characters = new List<CharacterInfo>();

	}

	[ResponseType(nameof(CharacterInfo))]
	[Message(OuterOpcode.GetCharacter_C2G)]
	[ProtoContract]
	public partial class GetCharacter_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long CharaId { get; set; }

	}

	[ResponseType(nameof(TransferResponse_Actor))]
	[Message(OuterOpcode.TransferRequest_Actor)]
	[ProtoContract]
	public partial class TransferRequest_Actor: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int MapIndex { get; set; }

	}

	[Message(OuterOpcode.TransferResponse_Actor)]
	[ProtoContract]
	public partial class TransferResponse_Actor: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.InputMove_C2M)]
	[ProtoContract]
	public partial class InputMove_C2M: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public long ActorId { get; set; }

		[ProtoMember(92)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Frame { get; set; }

		[ProtoMember(3)]
		public StateInfo State { get; set; }

		[ProtoMember(4)]
		public Vector3Info MovePosition { get; set; }

		[ProtoMember(5)]
		public float YRotation { get; set; }

		[ProtoMember(6)]
		public float JumpLeg { get; set; }

		[ProtoMember(7)]
		public float NSpeed { get; set; }

	}

	[Message(OuterOpcode.ResultMove_M2C)]
	[ProtoContract]
	public partial class ResultMove_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Frame { get; set; }

		[ProtoMember(3)]
		public StateInfo State { get; set; }

		[ProtoMember(4)]
		public Vector3Info MovePosition { get; set; }

		[ProtoMember(5)]
		public float YRotation { get; set; }

		[ProtoMember(6)]
		public float JumpLeg { get; set; }

		[ProtoMember(7)]
		public float NSpeed { get; set; }

	}

	[Message(OuterOpcode.Input_UseSkill_C2M)]
	[ProtoContract]
	public partial class Input_UseSkill_C2M: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long TargetId { get; set; }

		[ProtoMember(3)]
		public int Frame { get; set; }

		[ProtoMember(4)]
		public int SkillId { get; set; }

		[ProtoMember(5)]
		public Vector3Info Direction { get; set; }

	}

	[Message(OuterOpcode.Result_UseSkill_M2C)]
	[ProtoContract]
	public partial class Result_UseSkill_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int SkillId { get; set; }

		[ProtoMember(3)]
		public long TargetId { get; set; }

		[ProtoMember(4)]
		public int Frame { get; set; }

		[ProtoMember(5)]
		public bool Success { get; set; }

	}

	[Message(OuterOpcode.StartSkill_M2C)]
	[ProtoContract]
	public partial class StartSkill_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int SkillId { get; set; }

		[ProtoMember(3)]
		public long TargetId { get; set; }

		[ProtoMember(4)]
		public int Frame { get; set; }

		[ProtoMember(5)]
		public Vector3Info Direction { get; set; }

		[ProtoMember(6)]
		public string State { get; set; }

	}

	[Message(OuterOpcode.FinishSkill_M2C)]
	[ProtoContract]
	public partial class FinishSkill_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Frame { get; set; }

		[ProtoMember(3)]
		public int SkillId { get; set; }

		[ProtoMember(4)]
		public int Damage { get; set; }

		[ProtoMember(5)]
		public string State { get; set; }

	}

	[ResponseType(nameof(GetUserInfo_G2C))]
	[Message(OuterOpcode.GetUserInfo_C2G)]
	[ProtoContract]
	public partial class GetUserInfo_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.GetUserInfo_G2C)]
	[ProtoContract]
	public partial class GetUserInfo_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string UserName { get; set; }

		[ProtoMember(2)]
		public long Phone { get; set; }

		[ProtoMember(3)]
		public string Email { get; set; }

		[ProtoMember(4)]
		public string Sex { get; set; }

		[ProtoMember(5)]
		public string Title { get; set; }

	}

	[ResponseType(nameof(SetUserInfo_G2C))]
	[Message(OuterOpcode.SetUserInfo_C2G)]
	[ProtoContract]
	public partial class SetUserInfo_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long Phone { get; set; }

		[ProtoMember(2)]
		public string Email { get; set; }

		[ProtoMember(3)]
		public string Sex { get; set; }

		[ProtoMember(4)]
		public string Title { get; set; }

	}

	[Message(OuterOpcode.SetUserInfo_G2C)]
	[ProtoContract]
	public partial class SetUserInfo_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long Phone { get; set; }

		[ProtoMember(2)]
		public string Email { get; set; }

		[ProtoMember(3)]
		public string Sex { get; set; }

		[ProtoMember(4)]
		public string Title { get; set; }

	}

	[ResponseType(nameof(M2C_TestResponse))]
	[Message(OuterOpcode.C2M_TestRequest)]
	[ProtoContract]
	public partial class C2M_TestRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string request { get; set; }

	}

	[Message(OuterOpcode.M2C_TestResponse)]
	[ProtoContract]
	public partial class M2C_TestResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string response { get; set; }

	}

	[ResponseType(nameof(Actor_TransferResponse))]
	[Message(OuterOpcode.Actor_TransferRequest)]
	[ProtoContract]
	public partial class Actor_TransferRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int MapIndex { get; set; }

	}

	[Message(OuterOpcode.Actor_TransferResponse)]
	[ProtoContract]
	public partial class Actor_TransferResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(G2C_EnterMap))]
	[Message(OuterOpcode.C2G_EnterMap)]
	[ProtoContract]
	public partial class C2G_EnterMap: Object, IRequest
	{
		[ProtoMember(1)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.G2C_EnterMap)]
	[ProtoContract]
	public partial class G2C_EnterMap: Object, IResponse
	{
		[ProtoMember(1)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int Error { get; set; }

		[ProtoMember(3)]
		public string Message { get; set; }

// 自己unitId
		[ProtoMember(4)]
		public long MyId { get; set; }

	}

	[Message(OuterOpcode.MoveInfo)]
	[ProtoContract]
	public partial class MoveInfo: Object
	{
		[ProtoMember(1)]
		public List<float> X = new List<float>();

		[ProtoMember(2)]
		public List<float> Y = new List<float>();

		[ProtoMember(3)]
		public List<float> Z = new List<float>();

		[ProtoMember(4)]
		public float A { get; set; }

		[ProtoMember(5)]
		public float B { get; set; }

		[ProtoMember(6)]
		public float C { get; set; }

		[ProtoMember(7)]
		public float W { get; set; }

		[ProtoMember(8)]
		public int TurnSpeed { get; set; }

	}

	[Message(OuterOpcode.UnitInfo)]
	[ProtoContract]
	public partial class UnitInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int ConfigId { get; set; }

		[ProtoMember(3)]
		public int Type { get; set; }

		[ProtoMember(4)]
		public float X { get; set; }

		[ProtoMember(5)]
		public float Y { get; set; }

		[ProtoMember(6)]
		public float Z { get; set; }

		[ProtoMember(7)]
		public float ForwardX { get; set; }

		[ProtoMember(8)]
		public float ForwardY { get; set; }

		[ProtoMember(9)]
		public float ForwardZ { get; set; }

		[ProtoMember(10)]
		public List<int> Ks = new List<int>();

		[ProtoMember(11)]
		public List<long> Vs = new List<long>();

		[ProtoMember(12)]
		public MoveInfo MoveInfo { get; set; }

	}

	[Message(OuterOpcode.M2C_CreateUnits)]
	[ProtoContract]
	public partial class M2C_CreateUnits: Object, IActorMessage
	{
		[ProtoMember(2)]
		public List<UnitInfo> Units = new List<UnitInfo>();

	}

	[Message(OuterOpcode.M2C_CreateMyUnit)]
	[ProtoContract]
	public partial class M2C_CreateMyUnit: Object, IActorMessage
	{
		[ProtoMember(1)]
		public UnitInfo Unit { get; set; }

	}

	[Message(OuterOpcode.M2C_StartSceneChange)]
	[ProtoContract]
	public partial class M2C_StartSceneChange: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long SceneInstanceId { get; set; }

		[ProtoMember(2)]
		public string SceneName { get; set; }

	}

	[Message(OuterOpcode.M2C_RemoveUnits)]
	[ProtoContract]
	public partial class M2C_RemoveUnits: Object, IActorMessage
	{
		[ProtoMember(2)]
		public List<long> Units = new List<long>();

	}

	[Message(OuterOpcode.C2M_PathfindingResult)]
	[ProtoContract]
	public partial class C2M_PathfindingResult: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public float X { get; set; }

		[ProtoMember(2)]
		public float Y { get; set; }

		[ProtoMember(3)]
		public float Z { get; set; }

	}

	[Message(OuterOpcode.C2M_Stop)]
	[ProtoContract]
	public partial class C2M_Stop: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_PathfindingResult)]
	[ProtoContract]
	public partial class M2C_PathfindingResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public float X { get; set; }

		[ProtoMember(3)]
		public float Y { get; set; }

		[ProtoMember(4)]
		public float Z { get; set; }

		[ProtoMember(5)]
		public List<float> Xs = new List<float>();

		[ProtoMember(6)]
		public List<float> Ys = new List<float>();

		[ProtoMember(7)]
		public List<float> Zs = new List<float>();

	}

	[Message(OuterOpcode.M2C_Stop)]
	[ProtoContract]
	public partial class M2C_Stop: Object, IActorMessage
	{
		[ProtoMember(1)]
		public int Error { get; set; }

		[ProtoMember(2)]
		public long Id { get; set; }

		[ProtoMember(3)]
		public float X { get; set; }

		[ProtoMember(4)]
		public float Y { get; set; }

		[ProtoMember(5)]
		public float Z { get; set; }

		[ProtoMember(6)]
		public float A { get; set; }

		[ProtoMember(7)]
		public float B { get; set; }

		[ProtoMember(8)]
		public float C { get; set; }

		[ProtoMember(9)]
		public float W { get; set; }

	}

	[ResponseType(nameof(G2C_Ping))]
	[Message(OuterOpcode.C2G_Ping)]
	[ProtoContract]
	public partial class C2G_Ping: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.G2C_Ping)]
	[ProtoContract]
	public partial class G2C_Ping: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long Time { get; set; }

	}

	[Message(OuterOpcode.G2C_Test)]
	[ProtoContract]
	public partial class G2C_Test: Object, IMessage
	{
	}

	[ResponseType(nameof(M2C_Reload))]
	[Message(OuterOpcode.C2M_Reload)]
	[ProtoContract]
	public partial class C2M_Reload: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

	}

	[Message(OuterOpcode.M2C_Reload)]
	[ProtoContract]
	public partial class M2C_Reload: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_Login))]
	[Message(OuterOpcode.C2R_Login)]
	[ProtoContract]
	public partial class C2R_Login: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

	}

	[Message(OuterOpcode.R2C_Login)]
	[ProtoContract]
	public partial class R2C_Login: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string Address { get; set; }

		[ProtoMember(2)]
		public long Key { get; set; }

		[ProtoMember(3)]
		public long GateId { get; set; }

	}

	[ResponseType(nameof(G2C_LoginGate))]
	[Message(OuterOpcode.C2G_LoginGate)]
	[ProtoContract]
	public partial class C2G_LoginGate: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

		[ProtoMember(2)]
		public long GateId { get; set; }

	}

	[Message(OuterOpcode.G2C_LoginGate)]
	[ProtoContract]
	public partial class G2C_LoginGate: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long PlayerId { get; set; }

	}

	[Message(OuterOpcode.G2C_TestHotfixMessage)]
	[ProtoContract]
	public partial class G2C_TestHotfixMessage: Object, IMessage
	{
		[ProtoMember(1)]
		public string Info { get; set; }

	}

	[ResponseType(nameof(M2C_TestRobotCase))]
	[Message(OuterOpcode.C2M_TestRobotCase)]
	[ProtoContract]
	public partial class C2M_TestRobotCase: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int N { get; set; }

	}

	[Message(OuterOpcode.M2C_TestRobotCase)]
	[ProtoContract]
	public partial class M2C_TestRobotCase: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int N { get; set; }

	}

	[ResponseType(nameof(M2C_TransferMap))]
	[Message(OuterOpcode.C2M_TransferMap)]
	[ProtoContract]
	public partial class C2M_TransferMap: Object, IActorLocationRequest
	{
		[ProtoMember(1)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_TransferMap)]
	[ProtoContract]
	public partial class M2C_TransferMap: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

}