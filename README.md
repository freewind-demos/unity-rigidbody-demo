# Unity Rigidbody Demo

## 简介

演示Unity Rigidbody刚体组件的使用。

## 基本原理

Rigidbody让物体受物理引擎控制，可受力、碰撞、添加速度等。

## 教程

### 施加力

```csharp
// 持续力
rb.AddForce(Vector3.forward * speed);

// 瞬间冲量
rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

// 恒定速度
rb.velocity = Vector3.forward * speed;
```

### ForceMode

- Force：持续力（质量影响大）
- Acceleration：持续加速度（忽略质量）
- Impulse：瞬间冲量
- VelocityChange：瞬间速度改变

### 注意事项

- 物理相关代码放在FixedUpdate中
- 移动Kinematic物体用transform
- 非Kinematic物体用rb.velocity
