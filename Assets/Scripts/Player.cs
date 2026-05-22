using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    Vector2 inputVec;
    public float speed;
    public float playerHp = 100f;
    public float attackRate = 2f;      // 공격 간격
    bool isAttack;

    Rigidbody2D rigid;
    SpriteRenderer spriter;
    Animator anim;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriter = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    private void Start()
    {
        StartCoroutine(DefaultAttack());
    }

    private void Update()
    {
        inputVec.x = Input.GetAxisRaw("Horizontal");
        inputVec.y = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void LateUpdate()
    {
        anim.SetFloat("Speed", inputVec.magnitude);

        if (inputVec.x != 0)
            spriter.flipX = inputVec.x < 0;
    }

    void Move()
    {
        Vector2 nextVec = inputVec.normalized * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVec);
    }

    IEnumerator DefaultAttack()
    {
        while (true)
        {
            // 공격 시작
            isAttack = true;
            anim.SetBool("Attack", true);

            // 공격 애니메이션 끝날때까지 대기
            yield return new WaitForSeconds(0.1f);

            // 공격 끝
            isAttack = false;
            anim.SetBool("Attack", false);

            // 다음 공격까지 대기
            yield return new WaitForSeconds(attackRate);
        }
    }

    public void TakeDamage(float damage)
    {
        playerHp -= damage;
        StartCoroutine(HitFlash());
        //StartCoroutine(HitShake()); 좀 별로인듯?

        if (playerHp <= 0)
            Dead();
    }

    public void Dead()
    {

    }

    // 피격
    IEnumerator HitFlash()
    {
        spriter.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriter.color = Color.white;
    }

    // 피격시 플레이어 흔들림
    IEnumerator HitShake()
    {
        Vector3 origin = transform.position;
        transform.position += new Vector3(0.1f, 0, 0);
        yield return new WaitForSeconds(0.05f);
        transform.position = origin;
    }

    // 죽음
    IEnumerator DeadFade()
    {
        while (spriter.color.a > 0)
        {
            spriter.color = new Color(1, 1, 1, spriter.color.a - 0.05f);
            yield return new WaitForSeconds(0.05f);
        }
        gameObject.SetActive(false);
    }
}