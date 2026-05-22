using System.Collections;
using UnityEngine;

public class Enemy_Archer : Enemy
{
    public GameObject arrowPrefab;

    protected override void Awake()
    {
        base.Awake();

        _hp = 10f;
        _speed = 1.5f;
        _damage = 1f;
        _attackRange = 5f;
        _attackDelayTime = 0.8f;
        _attackCoolTime = 0.8f;
    }

    // 아처 Move 오버라이드
    protected override void Move()
    {
        float distanceX = Mathf.Abs(_player.position.x - transform.position.x);
        float distanceY = Mathf.Abs(_player.position.y - transform.position.y);

        if (distanceX < _attackRange && distanceY < 2.5f) // y 범위 넉넉하게
        {
            if (!isAttacking)
            {
                isAttacking = true;
                StartCoroutine(EnemyAttackRoutine());
            }
        }
        else
        {
            Vector2 dir = (_player.position - transform.position).normalized;
            _rigid.MovePosition(_rigid.position + dir * _speed * Time.fixedDeltaTime);
        }
    }

    protected override IEnumerator EnemyAttackRoutine()
    {
        isAttacking = true;
        _anim.SetTrigger("Attack");

        yield return new WaitForSeconds(0.2f);

        Vector2 dir = (_player.position - transform.position).normalized;
        GameObject arrow = Instantiate(arrowPrefab, transform.position, Quaternion.identity);
        arrow.GetComponent<Arrow>().Init(_damage, dir); // 방향이랑 데미지 넘겨줌

        yield return new WaitForSeconds(0.8f);

        isAttacking = false;
    }
}
