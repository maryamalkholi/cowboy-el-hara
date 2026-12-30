using UnityEngine;

// READY: the enemy walks to the hero, goes around walls, and hurts him when it is close
public class EnemyChase : MonoBehaviour
{
    public float speed = 3f;
    public int damage = 10;
    public float hitDistance = 1.4f;
    public float timeBetweenHits = 1f;
    public CharacterController controller;

    Transform player;
    Health playerHealth;
    float nextHitTime;

    // Used for walking around walls
    bool goingAround;
    float side = 1;
    float distanceAtWall;
    float giveUpTime;
    Vector3 heading;

    void Start()
    {
        GameObject hero = GameObject.FindWithTag("Player");
        player = hero.transform;
        playerHealth = hero.GetComponent<Health>();
    }

    void Update()
    {
        Vector3 toPlayer = player.position - transform.position;
        float height = Mathf.Abs(toPlayer.y);
        toPlayer.y = 0;

        if (toPlayer.magnitude <= hitDistance && height < 2.5f)
        {
            Look(toPlayer);
            controller.SimpleMove(Vector3.zero);
            HitPlayer();
        }
        else
        {
            Vector3 way = FindWay(toPlayer.normalized, toPlayer.magnitude);
            Look(way);
            controller.SimpleMove(way * speed);
        }
    }

    void HitPlayer()
    {
        if (Time.time < nextHitTime) return;
        nextHitTime = Time.time + timeBetweenHits;
        playerHealth.TakeDamage(damage);
    }

    void Look(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.01f) return;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, 360 * Time.deltaTime);
    }

    // Walk straight to the hero. If a wall is in the way, follow the wall until the way is free again
    Vector3 FindWay(Vector3 straight, float distance)
    {
        if (!goingAround)
        {
            heading = straight;
            if (!IsBlocked(straight)) return straight;

            goingAround = true;
            distanceAtWall = distance;
            giveUpTime = Time.time + 12;
            side = Random.value < 0.5f ? -1 : 1;
        }

        bool passedTheWall = distance < distanceAtWall - 0.3f && !IsBlocked(straight);
        if (passedTheWall || Time.time > giveUpTime)
        {
            goingAround = false;
            return heading;
        }

        // Lean back towards the wall a little, then turn away from it until there is space
        for (float angle = -Mathf.Min(60, 240 * Time.deltaTime); angle <= 180; angle += 15)
        {
            Vector3 way = Quaternion.Euler(0, angle * side, 0) * heading;
            if (!IsBlocked(way))
            {
                heading = way;
                return way;
            }
        }
        return -heading;
    }

    bool IsBlocked(Vector3 direction)
    {
        Vector3 chest = transform.position + Vector3.up;
        if (!Physics.SphereCast(chest, 0.45f, direction, out RaycastHit hit, 1.2f, ~0, QueryTriggerInteraction.Ignore)) return false;
        return !(hit.collider is CharacterController) && hit.normal.y < 0.6f;
    }
}
