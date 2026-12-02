# VoyageForge RPC Executor

Unity 2022.3 本地 Controller 执行包：`com.voyageforge.rpc-executor`。

## 本地执行核心

`VoyageForge.Rpc.Executor` 运行时程序集可独立使用。业务 Controller 继承 ControllerBase；注册工厂后，`executor.Local<MyController>()` 返回工厂创建的实例。RPC 相关基类和特性位于 VoyageForge.Rpc.Transport。下述 Session 示例需同时安装 Transport。

在 0.5.0 中，Console 和 Transport 分别依赖 Executor。每次调用 `Local<T>()` 都会执行对应的工厂。若要共享状态，可让工厂返回同一个实例。

```csharp
var executor = new LocalExecutor();
executor.Register(() => new MyController());
MyController controller = executor.Local<MyController>();
```

## Samples

`Samples~/Session` 演示调用方契约、Session API 注入、本地 Controller、DTO 自动生成和 Blackboard。生产项目建议将 Caller 与 Receiver 放在不同程序集，确保被调用方无需引用调用方接口。
