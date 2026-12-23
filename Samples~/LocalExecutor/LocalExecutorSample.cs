namespace VoyageForge.Rpc.Executor.Samples
{
    public static class LocalExecutorSample
    {
        public static string Run(string name = "VoyageForge")
        {
            var executor = new LocalExecutor();
            executor.Register(() => new GreetingController());
            return executor.Local<GreetingController>().Greet(name);
        }
    }

    public sealed class GreetingController : ControllerBase
    {
        public string Greet(string name) => "你好，" + name;
    }
}
