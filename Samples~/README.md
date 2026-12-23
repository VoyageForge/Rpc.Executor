# 本地执行器示例

导入「本地 Controller 调用」后，在任意场景点击 Play。Console 会输出 `LocalExecutor → 你好，VoyageForge`。

从 [LocalExecutorSample.cs](LocalExecutor/LocalExecutorSample.cs) 开始读。先为 GreetingController 注册工厂，再用 Local 取得实例并直接调用 Greet。整个过程只依赖 Executor。
