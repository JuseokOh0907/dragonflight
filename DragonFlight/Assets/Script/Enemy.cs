using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float moveSpeed = 1.3f;
    public GameObject effect;

    void Start()
    {
        
    }

    void Update()
    {
        float distanceY = moveSpeed * Time.deltaTime;
        transform.Translate(0, -distanceY, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //trigger 충돌일경우 한번실행
        if (collision.gameObject.CompareTag("Bullet"))
        {
            SoundManager.instance.SoundDie();

            GameManager.Instance.AddScore(100);
            //이펙트 생성
            GameObject go = Instantiate(effect, transform.position, Quaternion.identity);
            Destroy(go, 1);

            //적충돌
            //적삭제
            Destroy(collision.gameObject);

            //자기자신삭제
            Destroy(gameObject);
        }
    }

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Bullet"))
    //    {
    //        Destroy(collision.gameObject);

    //        Destroy(gameObject);
    //    }
    //}
}
