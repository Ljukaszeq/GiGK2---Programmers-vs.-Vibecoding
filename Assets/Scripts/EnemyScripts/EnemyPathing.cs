using UnityEngine;

public class EnemyPathing : MonoBehaviour
{
    [Header("Ustawienia Wroga")]
    public Transform[] waypoints; 
    public float moveSpeed = 3f; 
    public float rotationSpeed = 5f; 

    private int currentWaypointIndex = 0;

    void Start()
    {
        if (waypoints.Length > 0)
        {
            transform.position = waypoints[0].position;
        }
    }

    void Update()
    {
        if (waypoints.Length == 0 || currentWaypointIndex >= waypoints.Length)
        {
            return;
        }

        Transform targetWaypoint = waypoints[currentWaypointIndex];

        transform.position = Vector3.MoveTowards(transform.position, targetWaypoint.position, moveSpeed * Time.deltaTime);

        Vector3 direction = targetWaypoint.position - transform.position;
        direction.y = 0; 
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.2f)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= waypoints.Length)
            {
                GameObject baseObj = GameObject.FindWithTag("Baza"); 
                if (baseObj != null)
                {
                }
            }
        }
    }
}