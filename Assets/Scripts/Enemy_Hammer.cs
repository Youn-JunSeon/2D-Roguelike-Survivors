using UnityEngine;

public class Enemy_Hammer : Enemy
{
    protected override void Awake()
    {
        base.Awake();

        _hp = 10f;
        _speed = 1.5f;
        _damage = 1f;
        _attackRange = 0.7f;
        _attackDelayTime = 0.2f;
        _attackCoolTime = 0.8f;
    }
}
