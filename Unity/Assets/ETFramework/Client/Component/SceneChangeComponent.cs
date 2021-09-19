using UnityEngine;
using UnityEngine.SceneManagement;

namespace ET
{
	public class SceneChangeComponent: Component
    {
		public AsyncOperation op;
		public ETTask tcs;

		public int displayProgress = 0;
		public int toProgress = 0;
    }

	public class SceneChangeComponentUpdateSystem: UpdateSystem<SceneChangeComponent>
    {
        public override void Update(SceneChangeComponent self)
        {
			self.Doprogress();

            if (!self.op.isDone) return;
            if (self.tcs == null) return;
            
			// 让用户完整的看到100%的进度显示后才结束tcs
			if (self.displayProgress == 101)
			{
				ETTask tcs = self.tcs;
				self.tcs = null;
				tcs.SetResult();
			}
        }
    }

	public static class SceneChangeComponentSystem
	{
		public static void Doprogress(this SceneChangeComponent self){
			// 90%前用op.progress
			if(self.op.progress < 90)
			{
				self.toProgress = (int)self.op.progress;
				if(self.displayProgress < self.toProgress)
				{
					++self.displayProgress;
				}
			// 90%-100%用帧循环自增
			}else{
				self.toProgress = 101;
				if(self.displayProgress < self.toProgress){
					++self.displayProgress;
				}
			}
			
		}
		public static async ETTask ChangeSceneAsync(this SceneChangeComponent self,string sceneName)
		{
			self.tcs = ETTask.Create(true);
			// 加载scene 
			self.op = SceneManager.LoadSceneAsync(sceneName);
			//this.loadMapOperation.allowSceneActivation = false;
			await self.tcs;
		}

		// 供进度条或进度文字调用
		public static int Process(this SceneChangeComponent self)
        {
            if (self.op == null)
            {
                return 0;
            }
            return (int)(self.op.progress * 100);
        }
	}

	public class SceneChangeComponentDestroySystem: DestroySystem<SceneChangeComponent>
    {
        public override void Destroy(SceneChangeComponent self)
        {
            self.op = null;
            self.tcs = null;
        }
    }
}