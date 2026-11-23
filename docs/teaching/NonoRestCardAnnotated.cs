// ============================================================================
//  教学案例：一张 mod 卡从「一堆数值」到「游戏里能打出去的东西」
//  卡名：小憩   id：CARD.NONO_REST_CARD   角色池：necrobinder（亡灵法师）
//  类型：技能   稀有度：稀有   费用：2   目标：自己
//  效果：获得 15 点格挡；给予所有敌人 2 层虚弱；下回合获得 2 点能量
//  升级：格挡 15 -> 18（其余不变）
//
//  这份文件是「注释版」，和真正进游戏的 ModCard/Cards/NonoRestCard.cs 逐行等价，
//  唯一区别是注释多了几十倍。它本身也过编译器（探针 0 警告 0 错误），可以放心照抄。
// ============================================================================

// ---- 1. using：只引真正用到的东西，多引一个都会让你误以为某个 API 存在 ----
using System.Collections.Generic;              // IEnumerable<DynamicVar>
using System.Threading.Tasks;                  // Task / await（OnPlay 是异步的）
using MegaCrit.Sts2.Core.Combat;                // CombatState（拿"全场敌人"用）
using MegaCrit.Sts2.Core.Commands;              // DamageCmd / CreatureCmd / PowerCmd / PlayerCmd
using MegaCrit.Sts2.Core.Entities.Cards;        // CardType / CardRarity / TargetType / CardPlay
using MegaCrit.Sts2.Core.GameActions.Multiplayer; // PlayerChoiceContext（多人也要能选目标）
using MegaCrit.Sts2.Core.Localization.DynamicVars; // DamageVar / BlockVar / PowerVar / EnergyVar
using MegaCrit.Sts2.Core.Models;                // CardModel 本身
using MegaCrit.Sts2.Core.Models.Powers;         // WeakPower（虚弱）
using MegaCrit.Sts2.Core.ValueProps;            // ValueProp.Move（数值性质标记）
using MegaCrit.Sts2.Core.Logging;               // Log.Info：给自己留证据

// ---- 2. 命名空间：随便写，但类名不能随便 —— 类名就是卡 id ----
// 游戏会反射扫描 mod 程序集里所有 CardModel 子类（ModelDb.cs:81/99/106），
// 然后把 类型名 转成 UPPER_SNAKE 当作 id：NonoRestCard -> CARD.NONO_REST_CARD。
// 所以：两张卡类名相同 = id 撞车 = 覆盖或报错。类名是主键，不是装饰。
namespace NonoDoomCard.Cards;

// ---- 3. 类声明：sealed 表示不再派生（原版卡几乎都 sealed） ----
public sealed class NonoRestCard : CardModel
{
    // ---- 4. GainsBlock：这一位决定"格挡类遗物/修正认不认它" ----
    // 带格挡的卡必须写，原版 Blur.cs 同款。漏了不会崩，但"格挡翻倍"这类效果会静默失效。
    public override bool GainsBlock => true;

    // ---- 5. CanonicalVars：这张卡的"数值表"，也是本地化变量名的来源 ----
    // 游戏在模型实例化时读它，把每个 var 注册进 DynamicVars；
    // 描述里的 {Block:diff()} 就是从这张表里按名字取值并显示。
    // 变量名不是随便起：BlockVar 注册名 = "Block"，PowerVar<WeakPower> 注册名 = "WeakPower"，
    // EnergyVar 注册名 = "Energy"。写错一个字母，卡面就会显示成原始 token。
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        // 格挡 15。ValueProp.Move = 「出牌动作产生的数值」，会参与力量/敏捷/易伤等常规修正；
        // 对比自伤用的是 Unblockable | Unpowered（见原版 Breakthrough.cs），那两个是"不受修正"。
        new BlockVar(15m, ValueProp.Move),

        // 虚弱 2 层。状态类数值一律用 PowerVar<对应Power类型>，
        // 读取时不能写 DynamicVars.WeakPower（没有这个成员），必须走索引器 DynamicVars["WeakPower"]。
        new PowerVar<WeakPower>(2m),

        // 能量 2 点（下回合发放）。注意 EnergyVar 只吃 int —— 写成 2m 会编译报错 CS1503。
        new EnergyVar(2)
    };

    // ---- 6. 构造函数：只决定"这卡是谁、几费、什么类型、打谁" ----
    // 四个参数缺一不可，顺序固定：费用, 类型, 稀有度, 目标。
    //   费用 2                -> 卡面左上角宝珠里的数字
    //   CardType.Skill        -> 类型牌显示"技能"，外框走 skill 版贴图
    //   CardRarity.Rare       -> 标题横幅变金色（横幅颜色跟稀有度，不跟角色）
    //   TargetType.Self       -> 出牌不需要选敌人（主效果是给自己上格挡）
    //                         注意：TargetType 只决定"选不选目标"，不决定 AoE 减益打几个，
    //                         后者由 OnPlay 里传什么集合决定 —— 这是最容易搞混的一点。
    public NonoRestCard()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    // ---- 7. OnPlay：真正结算的地方。async + await 是硬性要求 ----
    // 参数：choiceContext（选择上下文，多人联机时承载"谁在选"）、cardPlay（本次出牌信息）。
    // 卡里不要自己算伤害公式，全部调命令原语（Commands 命名空间），这样才和被 buff/遗物/易伤正确联动。
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 7.1 格挡：把 BlockVar 整个传进去（不是传数字），
        //     这样 "格挡+X" "格挡翻倍" 这类修正才会作用到它身上。
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        // 7.2 群体虚弱：Apply<T> 有一个接受 IEnumerable<Creature> 的重载，
        //     CombatState?.HittableEnemies 就是"当前能被选中的全部敌人"。
        //     千万不要用 cardPlay.Target —— 那只是"主目标"，TargetType.Self 时甚至是 null。
        //     数值用索引器取：DynamicVars["WeakPower"].BaseValue（decimal）。
        await PowerCmd.Apply<WeakPower>(choiceContext, CombatState?.HittableEnemies, DynamicVars["WeakPower"].BaseValue, Owner.Creature, this);

        // 7.3 下回合回能量：不是当场加。挂一个 EnergyNextTurnPower（StackType.Counter），
        //     玩家"能量重置"那一刻由它的 AfterEnergyReset 真正 GainEnergy 并移除自身。
        //     同款原版卡：Sidestep.cs:25 / Outmaneuver.cs:28，措辞见 SIDESTEP.description
        //     「下回合，获得{Energy:energyIcons()}。」
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, DynamicVars.Energy.IntValue, Owner.Creature, this);

        // 7.4 留证据：这条日志是"局内真的打出来了"的唯一客观凭据（日志在
        //     %APPDATA%/SlayTheSpire2/logs/godot.log）。写 mod 时永远给自己留一行。
        //     写法坑：不要在插值字符串的 {} 里写 DynamicVars["WeakPower"]，
        //     转义引号会让编译器报 CS1056；先取局部变量最省事。
        var weak = DynamicVars["WeakPower"].BaseValue;
        Log.Info($"[NonoRestCard] OnPlay: block={DynamicVars.Block.BaseValue}, weak={weak}, energy={DynamicVars.Energy.IntValue}");
    }

    // ---- 8. OnUpgrade：升级时只改"差值"，不是重写整套数值 ----
    // UpgradeValueBy 加一个增量（15 + 3 = 18）；卡面会自动显示 15 -> 18。
    // 经验法则（596 张原版卡统计）：纯数值升级 +2~+4，相对 +20%~50%；
    // 带效果的卡优先升效果，别一味抬数字。
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}

// ============================================================================
//  这张卡还牵扯到另外 4 处"代码/资源"，缺一处就不成卡：
//
//  (1) 注册（ModInitializer.cs，编译进同一个 dll）
//        [ModInitializer(nameof(Initialize))] public static class ModInitializer
//        {  public static void Initialize()
//           {  ModHelper.AddModelToPool<NecrobinderCardPool, NonoRestCard>();  } }
//        时机：必须在卡池冻结之前；晚一步就抛 it's too late!
//
//  (2) 本地化（pck 内，路径必须是 res://<modid>/localization/<lang>/cards.json）
//        { "NONO_REST_CARD.title": "小憩",
//          "NONO_REST_CARD.description":
//            "获得{Block:diff()}点[gold]格挡[/gold]。\n给予所有敌人{WeakPower:diff()}层[gold]虚弱[/gold]。\n下回合，获得{Energy:energyIcons()}。" }
//        语法：{变量名:diff()} 显示数值（升级后带 15->18 的染色），
//              [gold]...[/gold] 上金色，{Energy:energyIcons()} 按数量重复画能量图标。
//
//  (3) 立绘（pck 内）：images/packed/card_portraits/necrobinder/nono_rest_card.png（250x190）
//        文件名 = id 的小写蛇形；找不到就退化成 beta.png（图鉴里那张灰脸）。
//
//  (4) 清单（mods/NonoDoomCard/NonoDoomCard.json）：id/has_dll/has_pck/affects_gameplay 等，
//        三者（json/dll/pck）必须同名 = 文件夹名 = id。
// ============================================================================
