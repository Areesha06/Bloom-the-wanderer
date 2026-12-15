using UnityEngine; 

[DisallowMultipleComponent] // Ok so this make sure we dont add this script more than once on same object
public sealed class LibrarySpiderHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int health = 1; // health of spider and min makes sure value is at least 1
    [SerializeField] private AnimationClip deathClip; // death animation clip that we can put in insector
    private static readonly int DeathState = Animator.StringToHash("Base Layer.Spider_Death"); // ok so we convert anmation state name into hash for faster access
    private bool dying; // check if spider is already dying so we dont repeat death process
    private void OnTriggerEnter2D(Collider2D other) //ok so whenerv somehting interact with spider
    {
        if (dying || !other.TryGetComponent(out Projectile projectile) ||projectile.damagesPlayer || projectile.damage <= 0) // check if spider is dying or obj has no projectile or projectile is for player or has no damage so return
            return;
        Destroy(projectile.gameObject); // destroy projectile after it hit spider
        health -=projectile.damage; // recude spider health
        if (health > 0) // check if spider still has health left
            return; 
        dying = true; // ok so now we mark spider as dying so it cant get hit again
        foreach (Collider2D hitbox in GetComponentsInChildren<Collider2D>()) // go thru all colliders on spider and its children
            hitbox.enabled = false; // disable colliers so spider cant be hit again
        if (deathClip == null || !TryGetComponent(out Animator animator) ||!animator.isActiveAndEnabled || animator.runtimeAnimatorController == null || !animator.HasState(0, DeathState)) // check if death animation or animator is missing or death state dosnt exist
        {
            Destroy(gameObject); // if animation cant play then just destroy spider
            return; 
        }
        animator.Play(DeathState, 0, 0f); // play spider death anmation from start
        Destroy(gameObject, deathClip.length+0.05f); // destroy spider after animation finishes with tiny delay
    }
}