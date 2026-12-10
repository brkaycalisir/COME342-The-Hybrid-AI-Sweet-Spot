using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform leftPoint;
    public Transform rightPoint;
    public float speed = 2f;

    private bool movingRight = true;

    void Update()
    {
        if (movingRight)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                rightPoint.position,
                speed * Time.deltaTime
            );

            if (Vector2.Distance(transform.position, rightPoint.position) < 0.3f)
            {
                movingRight = false;
            }
        }
        else
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                leftPoint.position,
                speed * Time.deltaTime
            );

            if (Vector2.Distance(transform.position, leftPoint.position) < 0.3f)
            {
                movingRight = true;
            }
        }
    }
}