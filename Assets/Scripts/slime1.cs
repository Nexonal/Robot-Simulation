using UnityEngine;

[RequireComponent(typeof(Collider))]
public class slime1 : MonoBehaviour
{
    [Header("Growth")]
    [SerializeField] private float growthAmount = 0.5f;
    [SerializeField] private float maxScale = 5f;

    public void Grow()
    {
        Vector3 scale = transform.localScale;

        scale += Vector3.one * growthAmount;

        scale.x = Mathf.Min(scale.x, maxScale);
        scale.y = Mathf.Min(scale.y, maxScale);
        scale.z = Mathf.Min(scale.z, maxScale);

        transform.localScale = scale;
    }

    public void AttachToEnemy(Enemy enemy)
    {
        Rigidbody enemyRb = enemy.GetComponent<Rigidbody>();

        if (enemyRb == null)
            return;

        FixedJoint joint = gameObject.AddComponent<FixedJoint>();
        joint.connectedBody = enemyRb;
    }
}
