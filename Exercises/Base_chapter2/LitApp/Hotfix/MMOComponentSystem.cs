using System;
using Core;
namespace Hotfix{
    [ObjectSystem]
    public class MMOStartSystem : StartSystem<MMOComponent>
    {
        public override void Start(MMOComponent self)
        {
            Console.WriteLine($"准备开工了！.....................{self.comName} ");
            self.Start();
        }
    }
    public static class MMOComponentHelper
	{
        public static void Start(this MMOComponent self)
		{
            self.InitMapServer();
            self.InitSprites();
        }
        public static void InitMapServer(this MMOComponent self){
            Console.WriteLine($"Map initialization complete..................... ");
        }

        public static void InitSprites(this MMOComponent self){
            Console.WriteLine($"Sprites initialization complete..................... ");
        }
    }
}