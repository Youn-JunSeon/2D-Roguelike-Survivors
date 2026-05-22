using UnityEngine;

public class Enemy_Axe : Enemy
{
    protected override void Awake()
    {
        base.Awake();

        _hp = 10f;
        _speed = 1.5f;
        _damage = 1f;
        _attackRange = 1f;
        _attackDelayTime = 0.2f;
        _attackCoolTime = 0.8f;

        //git 테스트 주석
    }
}