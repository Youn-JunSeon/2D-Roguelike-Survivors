using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // 플레이어를 따라오게 만들기
    // 사정거리 안에 들어오면 공격
    // 데미지
    // 죽음
    protected bool isAttacking = false;

    protected float _hp;
    protected float _speed;
    protected float _damage;
    protected float _attackRange;
    protected float _attackDelayTime;
    protected float _attackCoolTime;

    protected Rigidbody2D _rigid;
    protected Animator _anim;
    protected SpriteRenderer _spriter;

    protected Transform _player;

    protected virtual void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _spriter = GetComponent<SpriteRenderer>();
    }

    protected virtual void Start()
    {
        _player = GameManager.instance.player.transform;
    }

    protected virtual void FixedUpdate()
    {
        Move();
    }

    private void LateUpdate()
    {
        _spriter.flipX = _player.position.x < transform.position.x;
    }

    // 공통 이동
    protected virtual void Move()
    {
        float distanceX = Mathf.Abs(_player.position.x - transform.position.x);
        float distanceY = Mathf.Abs(_player.position.y - transform.position.y);

        if (distanceX < _attackRange && distanceY < 0.2f) // y축 오차 범위 이내일 때만 공격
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

    protected virtual IEnumerator EnemyAttackRoutine()
    {
        _anim.SetTrigger("Attack");

        yield return new WaitForSeconds(_attackDelayTime); // 애니메이션 임팩트 타이밍

        GameManager.instance.player.TakeDamage(_damage);
        Debug.Log($"{gameObject.name} 공격! hp: {GameManager.instance.player.playerHp}");

        yield return new WaitForSeconds(_attackCoolTime); // 나머지 쿨타임

        isAttacking = false;
    }

    // 공통 데미지
    public virtual void TakeDamage(float damage)
    {
        _hp -= damage;
        if (_hp <= 0)
            Dead();
    }

    // 공통 죽음
    protected virtual void Dead()
    {
        StopAllCoroutines();
        isAttacking = false;
        gameObject.SetActive(false);
    }
}
