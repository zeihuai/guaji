// ============================================================
// 游戏全局枚举定义
// ============================================================

/// <summary>游戏模式</summary>
public enum GameMode
{
    Explore,
    Battle,
    LevelClear,    // 清理阶段
    Settlement,    // 结算界面
    Pause,
}

/// <summary>输入映射</summary>
public enum ActiveMap
{
    Player,
    UI,
    Battle,
    None,
}

/// <summary>品级</summary>
public enum Rarity
{
    White = 0,
    Green = 1,
    Blue = 2,
}

/// <summary>物品类型</summary>
public enum ItemType
{
    AttackCore,
    Affix,
    Gold,
    Dust,
    ExtractedSkill,
}

/// <summary>词缀类型</summary>
public enum AffixType
{
    DamageUp,
    CooldownReduction,
    RangeUp,
    Burn,
    Poison,
    Explosion,
    Chain,
    Pierce,
}

/// <summary>攻击核心类型</summary>
public enum AttackCoreType
{
    Fireball,
    PoisonSpore,
    LightningOrb,
}

/// <summary>伤害标签</summary>
public enum DamageTag
{
    Direct,
    Burn,
    Poison,
    Explosion,
    Chain,
    Pierce,
    BasicAttack,
    EnemySkill,
}

/// <summary>关卡目标类型</summary>
public enum LevelObjectiveType
{
    PushToEndAndKillElite,
    SurviveDuration,
    KillBossWithinTime,
}

/// <summary>敌人类型</summary>
public enum EnemyType
{
    Normal,
    Fast,
    Ranged,
    Elite,
    Boss,
}

/// <summary>怪物技能类型</summary>
public enum EnemySkillType
{
    MeleeSwipe,
    Projectile,
    AreaWarning,
    Summon,
    PassiveTrigger,
}

/// <summary>游戏状态（状态机用）</summary>
public enum GameState
{
    MainMenu,
    RunStart,
    InLevel,
    LevelClear,
    Extraction,
    Failure,
    HangDisplay,
}
