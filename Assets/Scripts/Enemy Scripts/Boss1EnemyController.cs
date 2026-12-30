using UnityEngine;
using System.Collections;

public class Boss1EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Transform centerFirePoint;
    [SerializeField] private Transform leftFirePoint;
    [SerializeField] private Transform rightFirePoint;
    
    private float nextFireTime = 0.0f;
    private float timer = 0.0f;
    private float waitTimer = 0.3f;

    // Set up attack patterns, such only one of them is active at a time
    // left to right pattern
    void ltr(){
        Shoot(leftFirePoint, nextFireTime);
        Shoot(centerFirePoint, nextFireTime + 1);
        Shoot(rightFirePoint, nextFireTime + 2);
    }

    // right to left pattern
    void rtl() {
        Shoot(rightFirePoint, nextFireTime);
        Shoot(centerFirePoint, nextFireTime + 1);
        Shoot(leftFirePoint, nextFireTime + 2);
    }
    
    // simultaneous lanes
    void simultaneous() {
        Shoot(leftFirePoint, nextFireTime);
        Shoot(centerFirePoint, nextFireTime);
        Shoot(rightFirePoint, nextFireTime);
    }
    
    // only left and right lanes
    void leftRight() {
        Shoot(leftFirePoint, nextFireTime);
        Shoot(rightFirePoint, nextFireTime);
    }

    // middle lane 3
    void center3() {
        for (int i = 0; i <= 2; i++) {
            Shoot(centerFirePoint, nextFireTime);
        };
    }

    // left lane 3
    void left3() {
        for (int i = 0; i <= 2; i++) {
            Shoot(leftFirePoint, nextFireTime);
        };
    }

    // right lane 3
    void right3() {
        for (int i = 0; i <= 2; i++) {
            timer += Time.deltaTime;

            if (timer >= waitTimer){
                Shoot(rightFirePoint, nextFireTime);
                timer -= waitTimer;
            }
        };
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
    void Start() {
        StartCoroutine(
            SelectAttack()
        );
    }

    IEnumerator SelectAttack() {
        while (true){
            // int attackType = Random.Range(0, 6);
            int attackType = 6;
            float attackTime = Random.Range(1.0f, 4.0f);

            switch (attackType)
            {
                // case 0:
                //     ltr();
                //     break;
                // case 1:
                //     rtl();
                //     break;
                // case 2:
                //     simultaneous();
                //     break;
                // case 3:
                //     leftRight();
                //     break;
                // case 4:
                //     center3();
                //     break;
                // case 5:
                //     left3();
                //     break;
                case 6:
                    right3();
                    break;
            }

            yield return new WaitForSeconds(attackTime);
        }
    }

    void Shoot(Transform fireLoc, float fireTime) {
        if (Time.time >= fireTime) {
            Instantiate(enemyData.projectilePrefab, fireLoc.position,
                         fireLoc.rotation);
            fireTime = Time.time + enemyData.fireRate;
        }
    }
}
