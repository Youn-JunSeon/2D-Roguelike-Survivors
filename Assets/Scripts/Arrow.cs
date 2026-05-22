using UnityEngine;

public class Arrow : MonoBehaviour
{
    Rigidbody2D rigid;
    float _damage;
    float _destroyTime = 5f; // 일정 시간 후 제거

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    void Update() // git 테스트용
    {
        // 현재 화살의 날아가는 속도(방향)를 각도로 변환
        // Atan2: y속도와 x속도로 각도 계산, Rad2Deg: 라디안 → 유니티 각도
        float angle = Mathf.Atan2(rigid.linearVelocity.y, rigid.linearVelocity.x) * Mathf.Rad2Deg;

        // 계산된 각도로 화살 회전 (z축 회전만 사용)
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void Init(float damage, Vector2 dir)
    {
        _damage = damage;

        // 플레이어와 화살의 y좌표 차이 계산
        // 양수: 플레이어가 위, 음수: 플레이어가 아래
        float distanceY = GameManager.instance.player.transform.position.y - transform.position.y;

        // 기본 높이(2.5f)에 y거리 보정값 더해서 포물선 높이 결정
        // 플레이어가 위에 있을수록 더 높이 쏨
        float arcHeight = 2.5f + distanceY;

        // x: 플레이어 방향으로 힘, y: 보정된 포물선 높이로 힘
        Vector2 force = new Vector2(dir.x * 5f, arcHeight);

        // Impulse: 순간적으로 한 번에 힘을 줌
        rigid.AddForce(force, ForceMode2D.Impulse);

        // _destroyTime 초 후 화살 오브젝트 제거
        Destroy(gameObject, _destroyTime);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        Debug.Log($"화살이 {col.gameObject.name} 에 닿음");

        if (col.CompareTag("Player"))
        {
            col.GetComponent<Player>().TakeDamage(_damage);
            Destroy(gameObject);
        }
        else if (!col.CompareTag("Enemy") && !col.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}