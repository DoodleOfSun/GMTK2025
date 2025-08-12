using UnityEngine;

public class BossRoom : MonoBehaviour
{
    public GameObject bossRoom;

    private bool isBoss = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.Instance.loopCount == 3 && !isBoss)
        {
            isBoss = true;
            this.transform.GetChild(0).gameObject.SetActive(false);
            Instantiate(bossRoom, this.transform);
        }
    }
}
