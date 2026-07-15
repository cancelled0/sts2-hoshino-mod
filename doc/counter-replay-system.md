# HoshinoCardModel 反击牌重放系统

## 1. 概述

反击牌重放系统允许一张反击牌在单次触发事件中执行多次反击效果。重放次数由**基础值**（卡牌自身定义）和**外部加成**（Power 等外部效果）两部分相加决定。

核心文件：
- `src/Card/HoshinoCardModel.cs` — 反击牌基类，包含重放循环和触发流程
- `src/Power/IHoshinoCounterPower.cs` — Power 接口，提供前置/后置钩子
- `src/Power/ComboPower.cs` — 参考实现：一次性"下一张反击牌 +1 重放"

---

## 2. 核心属性

### 2.1 重放次数

```csharp
// 卡牌自身定义的基础重放次数（子类可重写），默认 1
public virtual int BaseCounterRepeatCount => 1;

// 外部 Power 修改的加成值（私有，通过 ModifyCounterRepeatBonus 修改）
private int _counterRepeatBonus;

// 只读：当前外部加成值
public int CounterRepeatBonus => _counterRepeatBonus;

// 只读：实际重放次数 = 基础 + 加成
public int CounterRepeatCount => BaseCounterRepeatCount + _counterRepeatBonus;
```

### 2.2 修改加成

```csharp
// 传入最终期望的加成值（绝对值，非增量）
// 例：BaseCounterRepeatCount=3，Power 想翻倍 => ModifyCounterRepeatBonus(3) => 最终=6
public void ModifyCounterRepeatBonus(int amount) => _counterRepeatBonus = amount;
```

### 2.3 反击后卡牌去向

```csharp
// 默认弃置。子类可重写为 Hand（回手）或 Exhaust（消耗）
protected virtual PileType CounterResultPile => PileType.Discard;
```

| 值 | 行为 | 示例卡牌 |
|---|---|---|
| `PileType.Discard` | 进入弃牌堆（默认） | FightBack, HeavyKick, HitTheGround |
| `PileType.Hand` | 返回手牌，可再次触发 | Reflect |
| `PileType.Exhaust` | 消耗 | TheThirdHand |

---

## 3. 三种触发条件

### 3.1 OnDamaged — 受到伤害时（对标荆棘威慑机制）

**入口**: `BeforeDamageReceived`  
**时机**: 伤害结算**前**，可取消本次攻击  
**参数**: `PlayerChoiceContext cc`, `Creature dealer`（非空、非自身）

**执行流程**:
```
1. 门控检查：IsCounterCard && Trigger == OnDamaged
2. 手牌检查：IsInHand()
3. 目标检查：target == Owner.Creature
4. 来源检查：dealer != null && dealer != Owner.Creature
5. 防重入检查：_isCounterTriggering == false
6. 前置钩子：ApplyPreTriggerPowerBonuses(OnDamaged)
7. 加锁：_isCounterTriggering = true
8. 重放循环：for (r < CounterRepeatCount) { await OnCounterDamaged(cc, dealer) }
9. 广播：await BroadcastCounterTrigger(cc, OnDamaged)
10. 移牌：await MoveToCounterResultPile(cc)
11. 解锁：_isCounterTriggering = false
```

### 3.2 OnHpLost — 失去生命时

**入口**: `AfterCurrentHpChanged`  
**时机**: 生命值变化**后**  
**参数**: `decimal delta`（负数为失去生命）  
**特点**: 无 `PlayerChoiceContext`（`BroadcastCounterTrigger` 传入 `null`）

**执行流程**:
```
1. 门控检查：IsCounterCard && Trigger == OnHpLost
2. delta >= 0 跳过（仅失去生命时触发）
3. 手牌检查 + 目标检查 + 防重入检查
4. 前置钩子：ApplyPreTriggerPowerBonuses(OnHpLost)
5. 加锁 → 重放循环 OnCounterHpLost(delta) → 广播（cc=null）→ 移牌（无 cc 版本）→ 解锁
```

### 3.3 OnCardPlayed — 打出符合条件的牌时

**入口**: `AfterCardPlayed`  
**时机**: 卡牌打出**后**  
**参数**: `PlayerChoiceContext cc`, `CardPlay cardPlay`  
**特点**: 需额外重写 `ShouldTriggerOnCardPlayed(CardPlay)` 进行过滤

**执行流程**:
```
1. 门控检查：IsCounterCard && Trigger == OnCardPlayed
2. 手牌检查 + ShouldTriggerOnCardPlayed 过滤 + 防重入检查
3. 前置钩子：ApplyPreTriggerPowerBonuses(OnCardPlayed)
4. 加锁 → 重放循环 OnCounterCardPlayed(cc, cardPlay) → 广播 → 移牌 → 解锁
```

---

## 4. Power 接口

### 4.1 IHoshinoCounterPower

```csharp
public interface IHoshinoCounterPower
{
    // 【前置】反击重放循环之前调用（同步 void），用于修改卡牌状态
    void BeforeCounterTrigger(HoshinoCardModel card, CounterTrigger trigger) { }

    // 【后置】反击重放循环之后、广播阶段调用（异步），用于消费 Power 等
    Task OnCounterTriggered(PlayerChoiceContext? cc, CounterTrigger trigger);
}
```

### 4.2 调用时序

```
ApplyPreTriggerPowerBonuses(trigger)
  └─ foreach power in Owner.Powers
       └─ if power is IHoshinoCounterPower cp
            cp.BeforeCounterTrigger(this, trigger)   // 同步，可修改 CounterRepeatBonus

重放循环 (r < CounterRepeatCount)
  └─ await OnCounterXxx(...)

BroadcastCounterTrigger(cc, trigger)
  ├─ foreach card in Hand.OfType<HoshinoCardModel>()
  │    └─ await card.OnCounterTriggered(cc, trigger)  // 通知其他反击牌
  └─ foreach power in Owner.Powers
       └─ if power is IHoshinoCounterPower cp
            await cp.OnCounterTriggered(cc, trigger)   // 消费 Power
```

### 4.3 为何分前置/后置

`ComboPower` 需要在重放循环**之前**修改 `CounterRepeatCount`。如果只在后置 `OnCounterTriggered` 中修改，重放循环已经执行完毕，修改无效。因此引入 `BeforeCounterTrigger` 同步钩子。

---

## 5. 防重入机制

```csharp
private bool _isCounterTriggering;
```

**场景**: 当 `CounterResultPile == Hand`（如 Reflect）时，反击牌触发后返回手牌。如果反击效果中包含对自身的伤害（OnHpLost），会形成无限循环。

**方案**: 在三个触发入口处检查 `_isCounterTriggering`，若已在触发链中则直接返回。锁在重放循环和广播期间持续持有。

---

## 6. MoveToCounterResultPile 双版本

| 版本 | 参数 | 使用场景 | 实现 |
|---|---|---|---|
| 有 cc | `PlayerChoiceContext cc` | OnDamaged, OnCardPlayed | 使用 `CardCmd.Discard`/`CardCmd.Exhaust`（含动画） |
| 无 cc | — | OnHpLost（无 PlayerChoiceContext） | 使用 `CardPileCmd.Add`（静默移牌） |

---

## 7. 现有反击牌一览

| 卡牌 | 稀有度 | 触发条件 | 去向 | 备注 |
|---|---|---|---|---|
| FightBack | Basic | OnDamaged | Discard | 基础反击：对攻击者造成伤害 |
| HitTheGround | Common | OnDamaged | Discard | AOE 反击 |
| HeavyKick | Common | OnDamaged | Discard | 单伤 + 塞伤口 |
| Squat | Common | OnDamaged | Discard | 格挡 + 抽牌 |
| FollowUp | Uncommon | OnDamaged | Discard | 任意反击触发时追加 AOE |
| LeapForward | Uncommon | OnDamaged | Discard | 抽牌 |
| Reflect | Uncommon | OnDamaged | **Hand** | 回手反击 |
| Sharpen | Uncommon | **OnHpLost** | Discard | 失血时获得荆棘+活力 |
| Revenge | Ancient | OnDamaged | Discard | AOE + 灼烧 + 易伤 |
| TheThirdHand | Token | **OnCardPlayed** | **Exhaust** | 打出牌时复制 |

---

## 8. ComboPower 案例分析

```
打出 Combo（攻击牌）→ 施加 ComboPower(1) → 手中持有 FightBack（反击牌）
→ 敌人攻击 → FightBack.BeforeDamageReceived:
  1. ApplyPreTriggerPowerBonuses → ComboPower.BeforeCounterTrigger:
       _consumed = true
       card.ModifyCounterRepeatBonus(0 + 1) → CounterRepeatCount = 1 + 1 = 2
  2. 重放循环: OnCounterDamaged 执行 2 次
  3. BroadcastCounterTrigger → ComboPower.OnCounterTriggered:
       _consumed 为 true → Flash() + PowerCmd.Decrement → Amount 归零自动移除
  4. FightBack 进入弃牌堆
```
