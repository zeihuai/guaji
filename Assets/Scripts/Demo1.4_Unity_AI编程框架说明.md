# Demo 1.4 — Unity AI 编程框架说明

用途：把本文档交给 AI 编程助手，让它基于 `Demo1.3_当前开发依据版.md` 编写 Unity Demo 程序框架与核心玩法代码。

本文档重点不是再次解释玩法，而是约束代码结构、数据结构、扩展方式和可调数值入口。所有可变化的玩法数值必须数据驱动，不允许散落硬编码。

---

## 一、给 AI 编程助手的总任务

请使用 Unity 2D + C# 实现一个技能构筑型 Roguelite 半挂机 RPG Demo 框架。

开发目标：

- 优先完成可跑通的玩法闭环：开始挑战 -> 战斗 -> 掉落 -> 构筑 -> 关卡结算 -> 撤离 / 继续 -> 失败 / 保存撤离技能。
- 代码必须模块化、可扩展、可调数值。
- 玩法数值、怪物数值、Boss 技能数值、掉落概率、关卡配置、核心/词缀配置必须放在 ScriptableObject 或 JSON 配置中。
- 程序逻辑不能把具体数值写死在 MonoBehaviour 里。
- Demo 当前只实现 1 个攻击核心栏、4 个词缀槽、1 个恢复技能，但架构要允许后续扩展多个核心栏、被动栏、更多词缀、更多关卡和更多怪物技能。

推荐 Unity 版本：

- Unity 2022 LTS 或 2023 LTS。
- 2D 项目。
- 使用内置物理或简单碰撞检测即可。
- 不强制使用 DOTS、Addressables、复杂 ECS 或第三方框架。

交付要求：

- 能在 Unity Editor 中直接运行。
- 提供基础占位美术即可。
- 所有配置资产放在 `Assets/GameData/` 下。
- 所有核心脚本放在 `Assets/Scripts/` 下。
- UI 可以先用 UGUI 实现。
- 代码中保留必要注释，解释关键数据流和扩展点。

---

## 二、工程目录建议

```text
Assets/
  Scenes/
    Main.unity
  Scripts/
    Core/
    Configs/
    Combat/
    Skills/
    Affixes/
    Items/
    Inventory/
    Levels/
    Enemies/
    Drops/
    UI/
    Save/
    Utils/
  GameData/
    Player/
    Skills/
    Affixes/
    Enemies/
    EnemySkills/
    Levels/
    Drops/
    Economy/
    UI/
  Prefabs/
    Player/
    Enemies/
    Projectiles/
    Drops/
    UI/
  Art/
    Placeholder/
```

命名建议：

- ScriptableObject 类以 `Config` 结尾，例如 `AttackCoreConfig`。
- Runtime 实例以 `Instance` 或 `Runtime` 结尾，例如 `AttackCoreRuntime`。
- 系统管理器以 `System` 或 `Manager` 结尾，例如 `CombatSystem`、`DropSystem`。

---

## 三、核心架构原则

### 3.1 数据与逻辑分离

必须区分两层：

- 配置层：ScriptableObject / JSON，只保存静态数值和规则参数。
- 运行层：Runtime 类，保存本局挑战中的等级、品级、冷却、词缀槽、背包状态等。

示例：

- `AttackCoreConfig`：火球术的基础伤害、攻击间隔、射程、投射物 prefab、适配词缀标签。
- `AttackCoreRuntime`：本局中的火球术 Lv.2、绿色、当前冷却、是否装备。

禁止做法：

- 不要在 `FireballSkill.cs` 里写死 `18`、`1.3`、`8`。
- 不要在 Boss 脚本里写死 `4800`、`70%`、`40%`、`10%`。
- 不要把掉落概率写在怪物死亡函数里。

### 3.2 规则可扩展

当前 Demo 只做 3 个攻击核心和 8 个词缀，但代码结构要支持：

- 新增攻击核心。
- 新增词缀。
- 新增怪物。
- 新增怪物技能。
- 新增关卡。
- 新增掉落表。
- 后续加入被动核心、恢复词缀、魔盒、挂机地图。

新增内容应尽量通过新建配置资产完成，而不是改核心系统代码。

### 3.3 事件驱动

建议建立简单事件中心或 C# event，用于解耦系统。

关键事件：

- `OnEnemyKilled`
- `OnItemDropped`
- `OnItemPicked`
- `OnAttackCoreEquipped`
- `OnAffixInserted`
- `OnAffixReplaced`
- `OnItemMerged`
- `OnPlayerDamaged`
- `OnPlayerDied`
- `OnLevelStarted`
- `OnLevelCompleted`
- `OnRunFailed`
- `OnRunExtracted`
- `OnPotionUsed`

---

## 四、核心数据类型

### 4.1 枚举

```csharp
public enum Rarity
{
    White,
    Green,
    Blue
}

public enum ItemType
{
    AttackCore,
    Affix,
    Gold,
    Dust,
    ExtractedSkill
}

public enum AffixType
{
    DamageUp,
    CooldownReduction,
    RangeUp,
    Burn,
    Poison,
    Explosion,
    Chain,
    Pierce
}

public enum AttackCoreType
{
    Fireball,
    PoisonSpore,
    LightningOrb
}

public enum DamageTag
{
    Direct,
    Burn,
    Poison,
    Explosion,
    Chain,
    Pierce,
    EnemySkill
}

public enum LevelObjectiveType
{
    PushToEndAndKillElite,
    SurviveDuration,
    KillBossWithinTime
}
```

### 4.2 通用数值倍率配置

`ProgressionConfig`

| 字段 | 类型 | 当前值 | 说明 |
|---|---|---:|---|
| whiteMultiplier | float | 1.0 | 白色品级倍率 |
| greenMultiplier | float | 1.5 | 绿色品级倍率 |
| blueMultiplier | float | 2.0 | 蓝色品级倍率 |
| level1Multiplier | float | 1.0 | Lv.1 倍率 |
| level2Multiplier | float | 1.25 | Lv.2 倍率 |
| level3Multiplier | float | 1.5 | Lv.3 倍率 |
| maxLevel | int | 3 | 当前 Demo 等级上限 |
| maxRarity | Rarity | Blue | 当前 Demo 品级上限 |
| mergeCount | int | 2 | 二合一成长 |

扩展说明：

- 后续如果要开放紫色、橙色，只改品级枚举和配置，不改合成系统主体。
- 后续如果要三合一，只改 `mergeCount` 和合成判断。

---

## 五、玩家模块

### 5.1 PlayerConfig

| 字段 | 类型 | 当前值 | 调整数值说明 |
|---|---|---:|---|
| maxHp | float | 100 | 玩家最大生命 |
| moveSpeed | float | 5 | 横向移动速度 |
| basicAttackDamage | float | 10 | 无核心时普通攻击伤害 |
| basicAttackInterval | float | 1.2 | 普通攻击间隔 |
| hitInvincibleTime | float | 0.3 | 受击无敌时间 |
| autoAttackEnabledDefault | bool | true | 默认是否开自动攻击 |
| autoPotionEnabledDefault | bool | true | 默认是否开自动补血 |

### 5.2 PotionConfig

| 字段 | 类型 | 当前值 | 调整数值说明 |
|---|---|---:|---|
| healPercent | float | 0.35 | 恢复最大生命百分比 |
| cooldown | float | 20 | 冷却秒数 |
| usesPerLevel | int | 3 | 每关使用次数 |
| autoUseHpPercent | float | 0.5 | 自动补血血线 |

### 5.3 PlayerController 职责

- 处理左右移动输入。
- 保存玩家生命、受击、死亡状态。
- 暴露 `TakeDamage(float amount)`。
- 暴露 `Heal(float amount)`。
- 不直接处理掉落、背包、词缀规则。

### 5.4 PlayerCombatController 职责

- 管理普通攻击和当前攻击核心释放。
- 如果没有装备攻击核心，释放普通攻击。
- 装备攻击核心后停止普通攻击。
- 处理手动攻击和自动攻击。
- 向 `SkillExecutor` 提交释放请求。

### 5.5 AutoCombatController 职责

- 查找距离玩家最近的敌人。
- 如果目标在射程内，停止并攻击。
- 如果目标不在射程内，向目标水平移动。
- 不判断 Boss 优先、精英优先、低血目标或密集区域。
- 不自动躲避 Boss 技能。

---

## 六、攻击核心系统

### 6.1 AttackCoreConfig

| 字段 | 类型 | 示例 | 说明 |
|---|---|---|---|
| id | string | fireball | 唯一 ID |
| displayName | string | 火球术 | UI 名称 |
| coreType | AttackCoreType | Fireball | 核心类型 |
| baseDamage | float | 18 | 基础伤害 |
| attackInterval | float | 1.3 | 攻击间隔 |
| range | float | 8 | 射程 |
| initialHitCount | int | 1 | 初始命中数 |
| projectileSpeed | float | 可调 | 投射物速度 |
| projectilePrefab | GameObject | FireballProjectile | 投射物 prefab |
| compatibleAffixes | AffixType[] | DamageUp 等 | 适配词缀 |
| vfxPrefab | GameObject | 可为空 | 释放特效 |
| sfx | AudioClip | 可为空 | 释放音效 |

### 6.2 当前攻击核心配置

| id | 名称 | 基础伤害 | 攻击间隔 | 射程 | 初始命中数 | 投射速度 | 适配词缀 |
|---|---|---:|---:|---:|---:|---|---|
| fireball | 火球术 | 18 | 1.3 | 8 | 1 | 中 | 伤害提高、冷却缩短、范围扩大、燃烧、爆炸、弹射、穿透 |
| poison_spore | 毒孢子 | 10 | 1.5 | 6 | 1 | 中 | 伤害提高、冷却缩短、范围扩大、中毒、爆炸、穿透 |
| lightning_orb | 闪电球 | 14 | 1.4 | 7 | 1 | 中 | 伤害提高、冷却缩短、范围扩大、爆炸、弹射、穿透 |

### 6.3 AttackCoreRuntime

运行时字段：

- `AttackCoreConfig config`
- `Rarity rarity`
- `int level`
- `float cooldownTimer`
- `Guid runtimeId`

核心计算：

```text
核心成长伤害 = baseDamage × rarityMultiplier × levelMultiplier
直接伤害 = 核心成长伤害 × damageUpMultiplier
```

注意：

- 爆炸、弹射、穿透的百分比基准是核心成长伤害。
- 爆炸、弹射、穿透不吃伤害提高词缀。
- 冷却缩短按攻击核心基础攻击间隔计算，最低攻击间隔 0.4 秒。

### 6.4 SkillExecutor 职责

- 根据当前核心和词缀槽计算本次释放的 `SkillCastContext`。
- 创建投射物。
- 处理命中回调。
- 按统一顺序结算：直接伤害 -> 状态 -> 爆炸 -> 穿透 -> 弹射 -> 死亡和掉落。
- 不直接管理 UI。

---

## 七、词缀系统

### 7.1 AffixConfig

| 字段 | 类型 | 示例 | 说明 |
|---|---|---|---|
| id | string | damage_up | 唯一 ID |
| displayName | string | 伤害提高 | UI 名称 |
| affixType | AffixType | DamageUp | 词缀类型 |
| compatibleCoreTypes | AttackCoreType[] | Fireball 等 | 适配核心 |
| levelValues | AffixLevelValue[] | 见下表 | 各等级基础值 |
| affectsDamageUpFormula | bool | true/false | 是否影响直接伤害公式 |
| icon | Sprite | 可为空 | UI 图标 |
| descriptionTemplate | string | 可调文本 | UI 描述模板 |

### 7.2 AffixRuntime

运行时字段：

- `AffixConfig config`
- `Rarity rarity`
- `int level`
- `int stackCount`
- `Guid runtimeId`
- `bool IsActiveFor(AttackCoreConfig currentCore)`

### 7.3 词缀槽规则

`AffixSlotSystem` 必须实现：

- 固定 4 个词缀槽，数量从配置读取，默认 4。
- 同一技能槽禁止重复打入同名词缀。
- 词缀打入空槽不消耗资源。
- 打入后根据当前核心判断生效或置灰。
- 词缀不能单独取下，只能被替换。
- 替换已有词缀需要二次确认，并消耗替换成本。
- 旧词缀替换后直接消失。

### 7.4 词缀可调数值

#### 伤害提高

| 等级 | 白色 | 绿色 | 蓝色 | 可调字段 |
|---|---:|---:|---:|---|
| Lv.1 | +20% | +30% | +40% | damageBonusPercent |
| Lv.2 | +40% | +60% | +80% | damageBonusPercent |
| Lv.3 | +60% | +90% | +120% | damageBonusPercent |

#### 冷却缩短

| 等级 | 白色 | 绿色 | 蓝色 | 可调字段 |
|---|---:|---:|---:|---|
| Lv.1 | -10% | -15% | -20% | cooldownReductionPercent |
| Lv.2 | -20% | -30% | -40% | cooldownReductionPercent |
| Lv.3 | -30% | -45% | -60% | cooldownReductionPercent |

额外配置：

| 字段 | 当前值 | 说明 |
|---|---:|---|
| minAttackInterval | 0.4 | 攻击间隔下限 |

#### 范围扩大

| 等级 | 白色 | 绿色 | 蓝色 | 可调字段 |
|---|---:|---:|---:|---|
| Lv.1 | +20% | +30% | +40% | rangeBonusPercent |
| Lv.2 | +40% | +60% | +80% | rangeBonusPercent |
| Lv.3 | +60% | +90% | +120% | rangeBonusPercent |

#### 燃烧

| 等级 | 白色每秒伤害 | 持续时间 | 可调字段 |
|---|---:|---:|---|
| Lv.1 | 4 | 3 | dotDamagePerSecond, duration |
| Lv.2 | 7 | 3 | dotDamagePerSecond, duration |
| Lv.3 | 10 | 4 | dotDamagePerSecond, duration |

品级只放大每秒伤害，不改变持续时间。

#### 中毒

| 等级 | 白色每秒伤害 | 持续时间 | 可调字段 |
|---|---:|---:|---|
| Lv.1 | 3 | 4 | dotDamagePerSecond, duration |
| Lv.2 | 5 | 4 | dotDamagePerSecond, duration |
| Lv.3 | 7 | 5 | dotDamagePerSecond, duration |

品级只放大每秒伤害，不改变持续时间。

#### 爆炸

| 等级 | 白色伤害系数 | 范围档位 | 可调字段 |
|---|---:|---|---|
| Lv.1 | 0.40 | 小 | damageRatio, radius |
| Lv.2 | 0.60 | 小 | damageRatio, radius |
| Lv.3 | 0.80 | 中 | damageRatio, radius |

规则：

- 爆炸伤害 = 核心成长伤害 × damageRatio × 品级倍率。
- 不吃伤害提高词缀。
- 爆炸不递归触发爆炸、弹射或穿透。

#### 弹射

| 等级 | 额外目标数 | 白色伤害系数 | 可调字段 |
|---|---:|---:|---|
| Lv.1 | 1 | 0.40 | targetCount, damageRatio |
| Lv.2 | 2 | 0.40 | targetCount, damageRatio |
| Lv.3 | 3 | 0.50 | targetCount, damageRatio |

规则：

- 弹射伤害 = 核心成长伤害 × damageRatio × 品级倍率。
- 品级只放大伤害系数，不增加额外目标数。
- 弹射后续命中可以触发燃烧、中毒、爆炸。

#### 穿透

| 等级 | 穿透数量 | 白色伤害系数 | 可调字段 |
|---|---:|---:|---|
| Lv.1 | 1 | 0.60 | pierceCount, damageRatio |
| Lv.2 | 2 | 0.60 | pierceCount, damageRatio |
| Lv.3 | 3 | 0.70 | pierceCount, damageRatio |

规则：

- 穿透后命中伤害 = 核心成长伤害 × damageRatio × 品级倍率。
- 品级只放大伤害系数，不增加穿透数量。
- 穿透后续命中可以触发燃烧、中毒、爆炸。

---

## 八、伤害与状态系统

### 8.1 DamageContext

建议所有伤害都通过统一上下文结算。

字段：

- `GameObject source`
- `GameObject target`
- `float amount`
- `DamageTag damageTag`
- `bool canTriggerOnHitAffixes`
- `AttackCoreRuntime sourceCore`
- `List<AffixRuntime> activeAffixes`

### 8.2 HealthComponent

通用生命组件，用于玩家、怪物、Boss。

职责：

- 当前生命、最大生命。
- 受伤、治疗、死亡。
- 死亡事件。
- 是否无敌。

### 8.3 StatusEffectSystem

支持：

- 燃烧。
- 中毒。

规则：

- 同一敌人可以同时有燃烧和中毒。
- 同类状态重复施加时刷新持续时间，不叠加层数。
- 状态伤害按 tick 结算，建议每 1 秒一次。
- 状态伤害不吃伤害提高词缀。

---

## 九、怪物与怪物技能系统

### 9.1 EnemyConfig

| 字段 | 类型 | 说明 |
|---|---|---|
| id | string | 唯一 ID |
| displayName | string | UI 名称 |
| prefab | GameObject | 怪物 prefab |
| enemyType | string/enum | normal / fast / ranged / elite / boss |
| baseHp | float | 基础生命 |
| baseDamage | float | 基础伤害 |
| moveSpeed | float | 移动速度 |
| attackRange | float | 攻击距离 |
| attackInterval | float | 攻击间隔 |
| contactDamageEnabled | bool | 是否接触伤害 |
| skills | EnemySkillConfig[] | 怪物技能列表 |
| dropTable | DropTableConfig | 掉落表 |
| expOrScoreValue | int | 可选，统计用 |

### 9.2 当前怪物基础配置

| id | 名称 | 类型 | 基础生命 | 基础伤害 | 移动速度 | 攻击方式 | 备注 |
|---|---|---|---:|---:|---|---|---|
| small_mushroom | 小菌怪 | normal | 30 | 8 | 中 | 近战 | 基础压力 |
| jumper_mushroom | 跳跳菇 | fast | 20 | 6 | 快 | 近战 | 贴脸压力 |
| spore_shooter | 孢子射手 | ranged | 25 | 7 | 慢 | 远程孢子弹 | 迫使移动 |
| fungus_guard | 巨菌守卫 | elite | 160 | 14 | 慢 | 近战重击 | 高价值目标 |
| rot_beast | 腐菌巨兽 | boss | 4800 | 11 | 慢 | Boss 技能 | 最终 Boss |

### 9.3 关卡倍率

`LevelDifficultyConfig`

| 关卡 | enemyHpMultiplier | enemyDamageMultiplier | resourceMultiplier |
|---|---:|---:|---:|
| 第 1 关 | 1.00 | 1.00 | 1.00 |
| 第 2 关 | 1.30 | 1.15 | 1.20 |
| 第 3 关 | 1.70 | 1.35 | 1.40 |

普通怪和精英怪运行时数值：

```text
实际生命 = baseHp × enemyHpMultiplier
实际伤害 = baseDamage × enemyDamageMultiplier，显示和扣血可向下或四舍五入，需统一
```

Boss 当前直接使用配置生命 4800，不再按第 3 关生命倍率放大。Boss 技能伤害可单独配置。

### 9.4 EnemySkillConfig

所有怪物技能都应配置化。

| 字段 | 类型 | 说明 |
|---|---|---|
| id | string | 技能唯一 ID |
| displayName | string | 技能名称 |
| skillType | enum | MeleeSwipe / Projectile / AreaWarning / Summon / PassiveTrigger |
| damage | float | 技能基础伤害 |
| cooldown | float | 冷却 |
| castTime | float | 前摇 |
| duration | float | 持续时间 |
| range | float | 释放距离 |
| radius | float | 范围半径 |
| projectileSpeed | float | 投射物速度 |
| warningTime | float | 预警时间 |
| warningPrefab | GameObject | 预警范围 prefab |
| effectPrefab | GameObject | 命中特效 |
| summonGroups | SpawnGroup[] | 召唤配置 |
| triggerHpPercents | float[] | 按血量百分比触发 |
| canRepeatAtSameThreshold | bool | 同一阈值是否可重复触发 |

### 9.5 当前怪物技能数值

#### 小菌怪：近战攻击

| 字段 | 当前值 | 调整数值说明 |
|---|---:|---|
| skillType | MeleeSwipe | 近战 |
| damage | 8 | 可由关卡伤害倍率放大 |
| cooldown | 1.2 | 可调攻击频率 |
| range | 0.8 | 近战距离 |
| castTime | 0.15 | 攻击前摇 |
| radius | 0.6 | 命中范围 |

#### 跳跳菇：快速近战

| 字段 | 当前值 | 调整数值说明 |
|---|---:|---|
| skillType | MeleeSwipe | 近战 |
| damage | 6 | 可由关卡伤害倍率放大 |
| cooldown | 0.9 | 比小菌怪更快 |
| range | 0.75 | 近战距离 |
| castTime | 0.1 | 前摇较短 |
| radius | 0.55 | 命中范围 |

#### 孢子射手：孢子弹

| 字段 | 当前值 | 调整数值说明 |
|---|---:|---|
| skillType | Projectile | 远程投射物 |
| damage | 7 | 可由关卡伤害倍率放大 |
| cooldown | 1.8 | 射击间隔 |
| range | 7 | 攻击距离 |
| castTime | 0.25 | 发射前摇 |
| projectileSpeed | 6 | 孢子弹速度 |
| projectileRadius | 0.25 | 碰撞半径 |

#### 巨菌守卫：近战重击

| 字段 | 当前值 | 调整数值说明 |
|---|---:|---|
| skillType | MeleeSwipe | 近战重击 |
| damage | 14 | 可由关卡伤害倍率放大 |
| cooldown | 2.2 | 攻击频率 |
| range | 1.2 | 攻击距离 |
| castTime | 0.45 | 明显前摇 |
| radius | 1.0 | 命中范围 |
| warningTime | 0.35 | 红色预警显示时间 |

#### 腐菌巨兽技能一：腐菌拍击

| 字段 | 当前值 | 调整数值说明 |
|---|---:|---|
| skillType | AreaWarning | 前方拍击 |
| damage | 22 | Boss 拍击伤害，可调 |
| cooldown | 3.5 | 技能冷却 |
| castTime | 0.8 | 前摇 |
| warningTime | 0.7 | 红色预警时间 |
| range | 2.2 | 前方距离 |
| radius | 1.4 | 命中区域 |
| knockback | 0 | Demo 可先不做击退 |

#### 腐菌巨兽技能二：毒孢子爆发

| 字段 | 当前值 | 调整数值说明 |
|---|---:|---|
| skillType | AreaWarning | 场地毒圈 |
| damagePerSecond | 8 | 毒圈每秒伤害 |
| cooldown | 6.0 | 技能冷却 |
| castTime | 0.3 | 释放前摇 |
| warningTime | 1.0 | 爆发前预警 |
| areaCount | 3 | 每次生成毒圈数量 |
| radius | 1.2 | 毒圈半径 |
| duration | 4.0 | 毒圈持续时间 |
| placementMode | RandomAroundPlayer | 可换成随机场地点 |

#### 腐菌巨兽技能三：召唤小菌怪

| 字段 | 当前值 | 调整数值说明 |
|---|---:|---|
| skillType | Summon | 召唤 |
| triggerHpPercents | 0.70, 0.40, 0.10 | Boss 剩余血量触发 |
| canRepeatAtSameThreshold | false | 每个阈值只触发一次 |
| summonDelay | 0.5 | 召唤延迟 |
| spawnAroundBossRadius | 4 | 召唤半径 |

召唤波次：

| 血量阈值 | 召唤内容 | 可调字段 |
|---|---|---|
| 70% | 4 个小菌怪 + 1 个跳跳菇 | SpawnGroup |
| 40% | 5 个小菌怪 + 2 个跳跳菇 | SpawnGroup |
| 10% | 6 个小菌怪 + 2 个跳跳菇 + 1 个孢子射手 | SpawnGroup |

### 9.6 EnemyAI 职责

普通怪 AI：

- 寻找玩家。
- 水平接近玩家。
- 进入攻击距离后释放配置技能。

远程怪 AI：

- 保持简单站位。
- 射程内释放孢子弹。
- 不做复杂风筝。

Boss AI：

- 按技能冷却选择可释放技能。
- 腐菌拍击和毒孢子爆发按冷却循环。
- 召唤技能按血量阈值触发。
- 不需要复杂行为树，Demo 可用状态机。

---

## 十、掉落系统

### 10.1 DropSystem 职责

- 监听敌人死亡。
- 根据敌人类型、关卡、掉落表生成掉落。
- 处理第 1 关首杀核心保底。
- 处理第 1 关精英词缀保底。
- 处理 Boss 固定掉落。
- 生成场景掉落物 prefab。
- 掉落物必须需要玩家点击拾取。

### 10.2 DropTableConfig

| 字段 | 类型 | 当前值 / 示例 |
|---|---|---|
| highValueDropMode | enum | WeightedOneOf |
| affixDropChance | float | 普通怪 0.05 / 精英 0.35 |
| coreDropChance | float | 普通怪 0.01 / 精英 0.31 |
| noHighValueChance | float | 普通怪 0.94 / 精英 0.34 |
| goldChance | float | 普通怪 0.20 / 精英 0.80 / Boss 1.00 |
| dustChance | float | 普通怪 0.08 / 精英 0.50 / Boss 1.00 |
| goldMin | int | 5 等 |
| goldMax | int | 10 等 |
| dustMin | int | 1 等 |
| dustMax | int | 3 等 |

### 10.3 高价值掉落表

| 来源 | 词缀概率 | 核心概率 | 不掉核心/词缀 |
|---|---:|---:|---:|
| 普通怪 | 5% | 1% | 94% |
| 精英怪 | 35% | 31% | 34% |

### 10.4 资源掉落表

| 来源 | 金币概率 | 魔尘概率 | 金币数量 | 魔尘数量 |
|---|---:|---:|---:|---:|
| 普通怪 | 20% | 8% | 5-10 | 1-3 |
| 精英怪 | 80% | 50% | 20-35 | 5-8 |
| Boss | 100% | 100% | 100 | 30 |

资源数量需要乘以关卡 `resourceMultiplier` 后取整。

### 10.5 品级表

所有来源的核心和词缀品级按关卡统一决定。

| 关卡 | 白色 | 绿色 | 蓝色 |
|---|---:|---:|---:|
| 第 1 关 | 100% | 0% | 0% |
| 第 2 关 | 85% | 15% | 0% |
| 第 3 关 | 70% | 25% | 5% |

### 10.6 保底规则

第 1 关起手核心保底：

- 第 1 关第一个被玩家击杀的小怪必定掉落 1 个随机攻击核心。
- 若该怪自然掉落已经是攻击核心，则不额外掉第二个。
- 若玩家 20 秒内没有击杀任何小怪，则在玩家附近生成 1 个随机攻击核心。
- 保底核心为第 1 关品级表，即白色 Lv.1。

第 1 关精英词缀保底：

- 第 1 关巨菌守卫必定掉落 1 个随机攻击词缀。
- 若自然掉落已经是词缀，则不额外掉第二个。
- 若自然掉落是攻击核心，则额外掉 1 个词缀。

Boss 固定掉落：

- 1 个攻击核心。
- 1 个词缀。
- 100 金币。
- 30 魔尘。
- 核心和词缀品级仍按第 3 关品级表。

---

## 十一、背包、物品与合成

### 11.1 ItemRuntime

字段：

- `Guid runtimeId`
- `ItemType itemType`
- `AttackCoreRuntime attackCore`
- `AffixRuntime affix`
- `int amount`

金币和魔尘可以不作为背包格物品，而由 `RunResourceState` 保存。

### 11.2 InventorySystem

规则：

- 战斗背包固定 16 格，格子数从配置读取。
- 攻击核心占 1 格，不堆叠。
- 同名、同品级、同等级词缀可堆叠，最大 5。
- 金币和魔尘不占格。
- 背包满时无法拾取核心或词缀。

### 11.3 MergeSystem

规则：

- 两个同名、同品级、同等级攻击核心合成，升 1 级。
- 两个同名、同品级 Lv.3 攻击核心合成，升阶到下一品级 Lv.1。
- 词缀同理。
- 当前装备核心可以与背包核心直接合成。
- 技能槽内词缀可以与背包词缀直接合成。
- 合成需要二次确认，不暂停战斗。
- 合成不消耗金币或魔尘。

### 11.4 AffixReplaceCostConfig

| 本轮替换次数 | 金币 | 魔尘 |
|---:|---:|---:|
| 1 | 0 | 0 |
| 2 | 30 | 0 |
| 3 | 40 | 0 |
| 4 | 50 | 25 |
| 5 | 60 | 35 |
| 6 | 70 | 45 |
| 7 | 80 | 55 |

扩展规则：

- 第 5 次及以后，每次在上一档基础上金币 +10、魔尘 +10。
- 替换次数是本轮挑战状态，撤离或失败后重置。

---

## 十二、关卡系统

### 12.1 LevelConfig

| 字段 | 类型 | 说明 |
|---|---|---|
| levelIndex | int | 关卡序号 |
| displayName | string | 关卡名 |
| objectiveType | LevelObjectiveType | 目标类型 |
| targetDuration | float | 生存时间或目标通关时间 |
| timeLimit | float | Boss 关限时 |
| difficultyConfig | LevelDifficultyConfig | 难度倍率 |
| spawnTimeline | SpawnTimelineEntry[] | 刷怪时间轴 |
| eliteSpawns | SpawnTimelineEntry[] | 精英刷新 |
| bossConfig | EnemyConfig | 最终 Boss，可为空 |
| resourceMultiplier | float | 资源倍率 |
| rarityTable | RarityTableConfig | 品级表 |

### 12.2 SpawnTimelineEntry

| 字段 | 类型 | 说明 |
|---|---|---|
| startTime | float | 开始秒数 |
| endTime | float | 结束秒数 |
| spawnGroups | SpawnGroup[] | 刷怪组 |
| spawnInterval | float | 刷新间隔 |
| maxAlive | int | 同时存活上限 |
| spawnArea | enum/Transform[] | 刷新区域 |

### 12.3 当前关卡配置摘要

第 1 关：蘑菇林入口

- 目标：推进到终点并击败终点精英。
- 目标时间：约 3 分钟。
- 怪物比例：小菌怪 75%，跳跳菇 25%。
- 精英：2 分 30 秒左右或到达终点时刷巨菌守卫。

第 2 关：腐叶空地

- 目标：固定区域生存 4 分钟。
- 怪物比例：小菌怪 55%，跳跳菇 30%，孢子射手 15%。
- 精英：约 1 分 15 秒和 3 分 15 秒出现巨菌守卫。

第 3 关：腐菌巨兽巢穴

- 目标：5 分钟内击败 Boss。
- Boss 前有 2 个巨菌守卫。
- 第 1 个约 45 秒出现，第 2 个约 90 秒出现。
- 击败 2 个巨菌守卫后进入 Boss 区。

### 12.4 RunState

本轮挑战状态：

- 当前关卡序号。
- 当前装备核心。
- 当前词缀槽。
- 背包。
- 金币。
- 魔尘。
- 本轮词缀替换次数。
- 当前关卡药剂剩余次数。
- 击杀数。
- 是否击败最终 Boss。

---

## 十三、结算、撤离与保存

### 13.1 LevelClearSystem

关卡目标完成后：

- 进入清理阶段。
- 停止刷怪。
- 不恢复药剂次数。
- 不重置替换次数。
- 场景掉落保留，允许玩家拾取。
- 显示撤离 / 继续按钮。

### 13.2 ExtractionSystem

撤离时：

- 当前背包奖励全部带走。
- 当前攻击核心 + 当前技能槽词缀打包为 `ExtractedSkillRuntime`。
- 如果没有装备攻击核心，则不生成撤离技能。
- 置灰词缀也保存，并标注是否生效。

### 13.3 FailureSystem

失败条件：

- 玩家死亡。
- Boss 关 5 分钟超时。

失败损失：

- 当前关卡奖励不获得。
- 背包道具随机损失 50%，向下取整。
- 金币损失 50%，向下取整。
- 魔尘损失 50%，向下取整。
- 当前装备核心和技能槽词缀不参与损失，但也不保存为撤离技能。
- 本轮装备构筑清空，返回 Demo 主界面。

### 13.4 SaveSystem

Demo 至少需要保存：

- 最近撤离技能记录。
- 挂机角色技能背包。
- 当前已装备挂机技能。

保存格式可先使用 JSON + `Application.persistentDataPath`。

`ExtractedSkillSaveData` 字段：

- coreId
- coreLevel
- coreRarity
- affixEntries
- clearedLevelIndex
- killCount
- defeatedFinalBoss
- obtainedAt
- hangPower

---

## 十四、UI 系统

### 14.1 必要 UI

上方战斗区：

- 玩家血条。
- Boss 血条。
- 当前关卡目标。
- 当前关卡计时。
- 当前关卡层数。
- 当前金币 / 魔尘。
- 场景掉落物。

下方构筑区：

- 当前攻击核心。
- 核心等级 / 品级。
- 4 个词缀槽。
- 词缀等级 / 品级。
- 生效 / 置灰状态。
- 蘑菇药剂次数和冷却。
- 自动攻击开关。
- 自动补血开关。
- 16 格背包。

结算 UI：

- 本关奖励。
- 当前构筑。
- 继续后的资源倍率。
- 失败损失 50% 提示。
- 撤离 / 继续按钮。

撤离技能 UI：

- 最近撤离技能列表。
- 核心、词缀、生效状态。
- 通关层数、击杀数、是否击败 Boss。
- 简化挂机战力。

### 14.2 UI 提示文本配置

建议建立 `UITextConfig`，避免文本写死。

必须可配置文本：

| key | 默认文本 |
|---|---|
| duplicate_affix_error | 同名词缀不能重复打入 |
| old_affix_lost_warning | 旧词缀不会返还 |
| insufficient_resource | 资源不足 |
| item_changed | 物品状态已变化 |
| fail_loss_warning | 失败会损失本轮背包、金币和魔尘的 50% |
| affix_inactive | 暂不生效 |
| affix_active | 已生效 |
| suitable_for_current_core | 适配当前技能 |
| not_suitable_for_current_core | 暂不生效 / 可留作材料 |

---

## 十五、建议脚本清单

### Core

- `GameBootstrap`
- `GameStateMachine`
- `EventBus`
- `TimeService`

### Configs

- `ProgressionConfig`
- `PlayerConfig`
- `PotionConfig`
- `AttackCoreConfig`
- `AffixConfig`
- `EnemyConfig`
- `EnemySkillConfig`
- `DropTableConfig`
- `LevelConfig`
- `RarityTableConfig`
- `AffixReplaceCostConfig`
- `UITextConfig`

### Combat

- `HealthComponent`
- `DamageSystem`
- `DamageContext`
- `StatusEffectSystem`
- `Projectile`
- `Hitbox`

### Skills

- `PlayerCombatController`
- `SkillExecutor`
- `AttackCoreRuntime`
- `BasicAttackController`
- `PotionController`

### Affixes

- `AffixRuntime`
- `AffixSlotSystem`
- `AffixEffectResolver`
- `AffixCompatibilityService`

### Enemies

- `EnemyController`
- `EnemyAI`
- `EnemySkillRunner`
- `BossController`
- `BossPhaseTrigger`

### Drops / Inventory

- `DropSystem`
- `DropPickup`
- `InventorySystem`
- `ItemRuntime`
- `MergeSystem`
- `AffixReplaceSystem`

### Levels

- `RunManager`
- `RunState`
- `LevelManager`
- `SpawnDirector`
- `LevelObjectiveTracker`
- `LevelClearSystem`
- `ExtractionSystem`
- `FailureSystem`

### UI

- `HUDController`
- `BuildPanelController`
- `InventoryPanelController`
- `ConfirmDialog`
- `LevelResultPanel`
- `ExtractionSkillPanel`
- `TooltipController`

### Save

- `SaveSystem`
- `ExtractedSkillSaveData`
- `HangSkillInventorySaveData`

---

## 十六、推荐开发顺序

### Milestone 1：基础战斗闭环

目标：

- 玩家可移动。
- 怪物可生成、接近、攻击。
- 玩家和怪物都有生命和死亡。
- 普通攻击可击杀小菌怪。

验收：

- 第 1 关场景中玩家能左右移动。
- 小菌怪能追玩家并造成伤害。
- 玩家普通攻击能打死小菌怪。

### Milestone 2：攻击核心与自动攻击

目标：

- 实现火球术、毒孢子、闪电球基础释放。
- 第一个核心可拾取并自动装备。
- 自动攻击和自动移动可用。

验收：

- 装备核心后普通攻击停止。
- 自动攻击会找最近敌人。
- 射程外会靠近，射程内会攻击。

### Milestone 3：词缀系统

目标：

- 实现 4 个词缀槽。
- 实现词缀生效 / 置灰。
- 实现伤害提高、冷却缩短、燃烧、中毒、爆炸、弹射、穿透。

验收：

- 同名词缀不能重复打入。
- 替换核心会刷新词缀生效状态。
- 爆炸、弹射、穿透不吃伤害提高词缀。

### Milestone 4：背包、掉落、合成

目标：

- 实现掉落表。
- 实现背包拾取。
- 实现核心 / 词缀二合一合成。
- 实现替换成本。

验收：

- 第 1 关首杀核心保底有效。
- 掉落品级按关卡表生成。
- 技能槽内词缀可以与背包词缀合成。

### Milestone 5：三关流程与 Boss

目标：

- 实现 3 个关卡。
- 实现清理阶段。
- 实现撤离 / 继续。
- 实现 Boss 三个技能。

验收：

- 第 2 关能生存 4 分钟结算。
- 第 3 关能进入 Boss 战。
- Boss 4800 血，5 分钟超时失败。
- Boss 在 70%、40%、10% 血量触发召唤。

### Milestone 6：保存与展示

目标：

- 撤离技能保存。
- 挂机角色技能背包展示。
- 简化挂机战力计算。

验收：

- 撤离后生成完整技能记录。
- 置灰词缀也保存并标注未生效。
- 重启后能读取撤离技能记录。

---

## 十七、关键验收用测试场景

### 测试 1：伤害公式

配置：

- 绿色 Lv.2 火球术。
- 白色 Lv.2 伤害提高。
- 白色 Lv.2 爆炸。

预期：

- 核心成长伤害 = 18 × 1.5 × 1.25 = 33.75。
- 直接伤害 = 33.75 × 1.4 = 47.25。
- 爆炸伤害按 33.75 × 0.60 计算，不按 47.25 × 0.60。

### 测试 2：弹射和穿透品级

配置：

- 白 / 绿 / 蓝 Lv.2 弹射。
- 白 / 绿 / 蓝 Lv.2 穿透。

预期：

- Lv.2 弹射永远是 2 个额外目标。
- Lv.2 穿透永远是 2 个穿透数量。
- 品级只改变后续命中伤害，不改变目标数。

### 测试 3：词缀置灰

配置：

- 当前核心为火球术。
- 词缀槽有燃烧和中毒。

预期：

- 燃烧生效。
- 中毒置灰。
- 换成毒孢子后，燃烧置灰，中毒生效。

### 测试 4：失败损失

配置：

- 背包有 7 格道具。
- 金币 101。
- 魔尘 41。

预期：

- 随机损失 3 格背包道具。
- 金币剩余 51 或损失 50，按实现统一。
- 魔尘剩余 21 或损失 20，按实现统一。
- 当前装备核心和技能槽词缀不参与损失，但不保存为撤离技能。

建议统一为：

```text
损失 = floor(当前数量 × 0.5)
剩余 = 当前数量 - 损失
```

### 测试 5：Boss 技能

预期：

- 腐菌拍击有红色预警，自动 AI 不躲。
- 毒孢子爆发每次生成 3 个毒圈，1 秒后生效，持续 4 秒。
- Boss 血量低于 70%、40%、10% 时各召唤一次小怪。
- 5 分钟未击败 Boss 判定失败。

---

## 十八、后续扩展预留

### 18.1 新攻击核心

新增核心时应只需要：

1. 新建 `AttackCoreConfig`。
2. 指定投射物 prefab。
3. 指定适配词缀。
4. 如有特殊命中逻辑，新增一个可插拔的 `SkillBehavior`，不要修改 `SkillExecutor` 主流程。

### 18.2 新词缀

新增词缀时应只需要：

1. 新建 `AffixConfig`。
2. 新增 `AffixEffect` 实现。
3. 在 `AffixEffectResolver` 注册。

### 18.3 新怪物技能

新增怪物技能时应只需要：

1. 新建 `EnemySkillConfig`。
2. 新增 `EnemySkillBehaviour` 实现。
3. 加到怪物配置的技能列表。

### 18.4 新关卡

新增关卡时应只需要：

1. 新建 `LevelConfig`。
2. 配置目标、刷怪时间轴、精英、Boss、品级表、资源倍率。
3. 加入关卡列表。

### 18.5 后续系统

预留但 Demo 不做：

- 被动核心栏。
- 被动词缀。
- 恢复词缀。
- 魔盒合成。
- 技能图鉴。
- 完整挂机地图。
- 多角色挂机队伍。

---

## 十九、AI 编程注意事项

请遵守：

- 先搭框架，再补表现。
- 先实现数据驱动配置，再写具体数值资产。
- 不要把 Demo 数值写死在战斗脚本中。
- 不要为了当前 3 个核心写不可扩展的 if/else 大堆逻辑。
- 可以用 switch 分发词缀效果，但要集中在 Resolver 中，方便后续替换为策略类。
- 所有确认框不暂停战斗。
- 自动攻击不是最优 AI，只做基础托管。
- Boss 技能需要有明显预警，但玩家自动 AI 不躲避。
- 所有可调文本和提示文本集中配置。

当前 Demo 以可验证玩法为优先，不要求最终美术质量。
