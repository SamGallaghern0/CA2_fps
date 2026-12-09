using UnityEngine;

public class BulletBehavior2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float OnscreenDelay = 3f;
    void Start()
    {
        Destroy(this.gameObject, OnscreenDelay);
    }
}
