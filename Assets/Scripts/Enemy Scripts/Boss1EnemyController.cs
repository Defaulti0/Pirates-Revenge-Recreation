using System.Collections;
using UnityEngine;

public class Boss1EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Transform centerFirePoint;
    [SerializeField] private Transform leftFirePoint;
    [SerializeField] private Transform rightFirePoint;


    private float nextFireTime = 0.0f;
    private float timer = 0.0f;

    void OnDestroy()
    {
        StopAllCoroutines();
    }

    // Set up attack patterns, such only one of them is active at a time
    // left to right pattern
    void Ltr()
    {
        Transform[] fireList = { leftFirePoint, centerFirePoint, rightFirePoint };

        if (timer < nextFireTime)
        {
            timer += Time.deltaTime;
        }
        else
        {
            StartCoroutine(
                SequentialFire(fireList)
            );
        }
    }

    // right to left pattern
    void rtl()
    {
        Transform[] fireList = { rightFirePoint, centerFirePoint, leftFirePoint };

        if (timer < nextFireTime)
        {
            timer += Time.deltaTime;
        }
        else
        {
            StartCoroutine(
                SequentialFire(fireList)
            );
        }
    }

    // simultaneous lanes

    void simultaneous()
    {
        Shoot(leftFirePoint, nextFireTime);
        Shoot(centerFirePoint, nextFireTime);
        Shoot(rightFirePoint, nextFireTime);
    }

    // only left and right lanes

    void leftRight()
    {
        if (timer < nextFireTime)
        {
            timer += Time.deltaTime;
        }
        else
        {
            StartCoroutine(
                BurstFire(leftFirePoint, nextFireTime)
            );
            StartCoroutine(
                BurstFire(rightFirePoint, nextFireTime)
            );
        }
    }

    // middle lane 3
    void center3()
    {
        if (timer < nextFireTime)
        {
            timer += Time.deltaTime;
        }
        else
        {
            StartCoroutine(
                BurstFire(centerFirePoint, nextFireTime)
            );
        }
    }

    // left lane 3
    void left3()
    {
        if (timer < nextFireTime)
        {
            timer += Time.deltaTime;
        }
        else
        {
            StartCoroutine(
                BurstFire(leftFirePoint, nextFireTime)
            );
        }
    }

    // right lane 3
    void right3()
    {
        if (timer < nextFireTime)
        {
            timer += Time.deltaTime;
        }
        else
        {
            StartCoroutine(
                BurstFire(rightFirePoint, nextFireTime)
            );
        }
    }

    /*
    === Coroutine (best for complex) ===
    StartCoroutine(DoSomething(params));
    
    === Invoke (simple delay) ===
    Invoke("DoSomething", 2f);
    
    === Update timer (manual) ===
    float timer = 0;
    
    void Update() { 
        timer += Time.deltaTime;
        if (timer > 2f) {
            DoSomething(); 
        }
    }
    */

    // Update is called once per frame
    void Start()
    {
        StartCoroutine(
            SelectAttack()
        );
    }

    IEnumerator SelectAttack()
    {
        while (true)
        {
            int attackType = Random.Range(0, 6);
            float attackTime = Random.Range(0.5f, 3.0f);

            switch (attackType)
            {
                case 0:
                    Ltr();
                    break;
                case 1:
                    rtl();
                    break;
                case 2:
                    simultaneous();
                    break;
                case 3:
                    leftRight();
                    break;
                case 4:
                    center3();
                    break;
                case 5:
                    left3();
                    break;
                case 6:
                    right3();
                    break;
            }

            yield return new WaitForSeconds(attackTime);
        }
    }

    void SpawnBullet(Transform fireLoc)
    {
        Instantiate(enemyData.projectilePrefab, fireLoc.position,
                         fireLoc.rotation);
    }

    void Shoot(Transform fireLoc, float fireTime)
    {
        if (Time.time >= fireTime)
        {
            SpawnBullet(fireLoc);
            fireTime = Time.time + enemyData.fireRate;
        }
    }

    IEnumerator BurstFire(Transform fireLoc, float fireTime)
    {
        for (int i = 0; i <= 2; i++)
        {
            SpawnBullet(fireLoc);
            yield return new WaitForSeconds(0.2f);
        }
    }

    IEnumerator SequentialFire(Transform[] fireLocList)
    {
        for (int i = 0; i <= fireLocList.Length - 1; i++)
        {
            SpawnBullet(fireLocList[i]);
            yield return new WaitForSeconds(0.2f);
        }
    }
}
