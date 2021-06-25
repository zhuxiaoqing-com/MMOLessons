using System;
namespace Core
{
    // [ObjectSystem]
    // public class MMOStartSystem : StartSystem<MMOComponent>
    // {
    //     public override void Start(MMOComponent self)
    //     {
    //         self.Init();
    //     }
    // }
    
    public class MMOComponent:Component
	{
        public  string comName = "MMOComponent Baby";
        public  string SpriteConfig ="";
        public  string MapConfig = "";

        public void Init(){
            Console.WriteLine($"活着就免不了要工作的.....................");
        }
    }
}