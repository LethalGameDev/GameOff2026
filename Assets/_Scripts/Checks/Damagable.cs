using UnityEngine;

//[RequireComponent (typeof(EnemyController))]
public class Damagable : MonoBehaviour
{
    [SerializeField] private float _damage;

    //private EnemyController _controller;
    //private Collider2D _collider;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null)
            return;

        var target = collision.GetComponent<IDamageable>();

        if (target == null)
        {
              return;
        }

        if (collision.TryGetComponent<IDamageable>(out IDamageable damageableObject))
        {
            if (collision.CompareTag("Player"))
            {
                damageableObject.TakeDamage(_damage);
            }
        }

    }

    private void Awake()
    {
        //_controller = GetComponent<EnemyController> ();
        //_collider = GetComponent<Collider2D> ();
    }
}
