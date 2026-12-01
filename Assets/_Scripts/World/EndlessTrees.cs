using UnityEngine;

public class EndlessTrees : MonoBehaviour
{
    [SerializeField] private Transform[] trees; // Drag all your trees here in the Inspector
    [SerializeField] private float speed = 20f;
    [SerializeField] private float endZ = -20f;   // Behind the car
    [SerializeField] private float startZ = 35f; // Far ahead of the car

    void Update()
    {
        foreach (Transform tree in trees)
        {
            // Move each tree backwards
            tree.Translate(Vector3.back * speed * Time.deltaTime, Space.World);

            // Teleport back to the front once it passes behind the car
            if (tree.position.z < endZ)
            {
                tree.position = new Vector3(tree.position.x, tree.position.y, startZ);
            }
        }
    }
}
