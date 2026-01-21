using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public bool enableSpawn = false;
    public GameObject enemy; //prefab으로 만든 적을 가져온다.
    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1, 0.5f);
    }

    //적을 생성하는 함수
    public void SpawnEnemy()
    {


        float randomX = Random.Range(-2.5f, 2.5f); //적이 나타날 x좌표를 랜덤으로 생성한다.

        if (enableSpawn)
        {
            Instantiate(enemy, new Vector3(randomX, transform.position.y, 0f), Quaternion.identity);

        }



    }






    void Update()
    {

    }
}