# 项目上下文

这是一个 Unity 2D 横版/挂机战斗 Demo，项目名为 `guaji`。

## 当前领域规则

- `zhujue01` 是主角 prefab。
- `kuloubing01` 是骷髅兵敌人 prefab。
- 战斗命中依赖动画事件确认出手时机；伤害、受击动画、闪白效果必须在攻击命中帧之后触发。
- 主角和怪物都使用 `HealthComponent` 处理血量、受伤、死亡和受伤事件。
- `HitFlashEffect` 负责角色受击后的闪白反馈。
- `PlayerController`、`PlayerCombatController`、`AutoCombatController` 共同处理主角移动、攻击节奏和自动战斗。
- `EnemyAI` 处理骷髅兵追击、攻击频率和受击动画行为。
- `EnemyController` 负责怪物初始化、死亡处理、注销和死亡动画保持。
- 没有用户明确指令时，不要随意修改已经确认 OK 的移动、朝向、攻击、受击、死亡和自动战斗规则。

## UI 约定

- UI 建议独立做成 prefab，再放入战斗场景运行。
- 战斗 HUD 参考风格是横版幻想战斗界面：上方血条/计时/资源，下方核心、词缀、背包、药剂和操作区。

## 文档约定

- 项目内 `.md` 文档优先使用中文记录。
- 与用户沟通时也尽量使用中文回答。
- 本文件用于记录共享项目词汇和当前玩法规则。
- `docs/adr/` 用于记录需要长期保留的架构或玩法决策。
- `docs/agents/` 用于记录 agent 配置。
