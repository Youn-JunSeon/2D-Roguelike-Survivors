using UnityEngine;

public class Reposition : MonoBehaviour
{
    private Transform player;
    private float boundsX = 35f;  // 60 / 2
    private float boundsY = 40f;  // 60 / 2

    private void Start()
    {
        player = GameManager.instance.player.transform;
    }

    private void Update()
    {
        float diffX = player.position.x - transform.position.x;
        float diffY = player.position.y - transform.position.y;

        if (Mathf.Abs(diffX) > boundsX)
        {
            float dirX = diffX > 0 ? 1 : -1;
            transform.Translate(Vector3.right * dirX * 60);
        }

        if (Mathf.Abs(diffY) > boundsY)
        {
            float dirY = diffY > 0 ? 1 : -1;
            transform.Translate(Vector3.up * dirY * 60);
        }
    }
}