using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

using ET;
namespace MMOGame
{

    /// <summary>
    /// 用户信息
    /// </summary>
    public class GamerInfo : Data
    {
        //电话
        public long Phone { get; set; }

        //邮箱
        [BsonIgnoreIfNull]
        public string Email { get; set; }

        //性别
        [BsonIgnoreIfNull]
        public string Sex { get; set; }

        //称号头衔
        [BsonIgnoreIfNull]
        public string Title { get; set; }

        // 目前角色
        public long LastChrara { get; set; }

        // 目前区服
        public int LastZone { get; set; }

    }
}