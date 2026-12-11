using UnityEngine;

public class ItemBehavior : MonoBehaviour
{
    [SerializeField] AudioClip collectSound;
    [SerializeField] float volume = 1f;

    public GameBehavior GameManager;

    private void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position, volume);
            Destroy(this.transform.gameObject);
            Debug.Log("Item collected!");
        }
        GameManager.Items += 1;
    }
}
