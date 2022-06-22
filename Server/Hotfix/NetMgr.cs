using ET;
using System.Collections.Generic;
using System.Linq;
namespace MMOGame
{
    public static class NetMgr
    {
        public static List<Scene> Scenes = new List<Scene>();
        public static Dictionary<string,ET.Entity> NetComponents = new Dictionary<string,ET.Entity>();

        public static ET.Entity GetNetComponent(string key){
            return NetComponents[key];
        }
        public static Scene GetScene(int id)
        {
            return Scenes[id];
        }

        public static Scene GetScene(string name){
            return Scenes.Find(s => s.Name == name);
        }

        public static Scene DomainScene(this ET.Entity entity)
        {
            return (Scene) entity.Domain;
        }

        public static DBComponent db(Session session){
            return session.DomainScene().GetComponent<DBComponent>();
        }

        public static DBComponent db(Scene scene){
            return scene.GetComponent<DBComponent>();
        }
    }
}