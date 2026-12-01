using UnityEngine;

public class EndlessRoad : MonoBehaviour
{
    public Material roadMat;
    public float speed = 1f;
    public float yOffSet = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        yOffSet = Mathf.Repeat(yOffSet + speed * Time.deltaTime, 1f);
        roadMat.SetTextureOffset("_BaseMap", new Vector2(0, yOffSet));

    }
}
