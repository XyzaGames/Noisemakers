using UnityEngine;

public class EnemyTracker : MonoBehaviour
{
    public static int enemycount=0;
    public int value=0;
    void Start()
    {
        enemycount+=value;
    }
    void Update() {
    }
    void OnDestroy()
    {
        enemycount-=value;
    }
}
