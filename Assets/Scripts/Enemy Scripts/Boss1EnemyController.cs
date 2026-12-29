using UnityEngine;

public class Boss1EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Transform centerFirePoint;
    [SerializeField] private Transform leftFirePoint;
    [SerializeField] private Transform rightFirePoint;
    
    private float nextFireTime = 0.0f;
    private float fireCooldown = 0.0f;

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

    // only middle lane
    void center() {
        Shoot(centerFirePoint, nextFireTime);
    }

    // left lane 3
    void left3() {
        for (int i = 0; i <= 2; i++) {
            Shoot(leftFirePoint, nextFireTime + i);
        };
    }

    // right lane 3
    void right3() {
        for (int i = 0; i <= 2; i++) {
            Shoot(rightFirePoint, nextFireTime + i);
        };
    }


    // Update is called once per frame
    void Update() {
        SelectAttack();
    }

    void SelectAttack() {
        int attackType = Random.Range(0, 7);
        fireCooldown = Random.Range(3.0f, 5.0f);
        
        fireCooldown -= Time.time;

        if (fireCooldown <= 0.0f){
            switch (attackType)
            {
                case 0:
                    ltr();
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
                    center();
                    break;
                case 5:
                    left3();
                    break;
                case 6:
                    right3();
                    break;
            }
        }
    }

    void Shoot(Transform fireLoc, float fireTime) {
        if (Time.time >= fireTime)
        {
            Instantiate(enemyData.projectilePrefab, fireLoc.position,
                         fireLoc.rotation);
            fireTime = Time.time + enemyData.fireRate;
        }
    }
}
