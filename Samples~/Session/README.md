# Session 双向 RPC 示例

本示例展示新的 Session 架构：

- 调用方通过 `[RpcInterface]` 声明 API 接口。
- Session 通过 `[RpcApi(typeof(...))]` 选择自己拥有的远端 API。
- 编译器在 Session 的 partial 声明中生成远端代理、公开构造函数，调用方直接使用 `new GameSession()`。
- 被调用方在 `SessionController` 上实现共享的 `ISessionApi`。
- 双端根据 Controller 名称、方法名、有序业务参数类型和方法声明的完整返回类型计算相同的 MethodId。
- DTO 在共享接口中生成，MemoryPack 序列化字段按参数声明顺序排列；参数名可以不同。CallId 仅用于调用关联；Runtime 不执行请求去重或结果缓存。
- 每个 Session 都有独立 Blackboard；示例将应用自定义的鉴权委托放入其中。

真实项目应让 `Caller` 和 `Receiver` 各自引用共享的 `Contracts` 程序集。这里放在同一个 Sample 程序集中只是为了便于展示完整装配流程。
