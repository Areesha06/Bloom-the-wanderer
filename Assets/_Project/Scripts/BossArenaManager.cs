using UnityEngine;
// so this is for boss arena, when to start the fight
public class BossArenaManager : MonoBehaviour
{
    public BossController boss; // when to trigger boss fight
    private bool fightStarted = false; //has fight been started or not
    void OnTriggerEnter2D(Collider2D other) // when player enter trigger area
    {
        if (fightStarted ==false && other.CompareTag("Player")) //if fight hasnt already been started and its player who enters
        {
            fightStarted = true; //start fihgt
            if (boss != null) // if bosscontroller hasnt been assigned yet
            {boss.StartBossBattle();} //start the boss fight
        }
    }
    public void OnBossDefeated() //if boss defeated
    {return;} //just return for now
}