using UnityEngine;
using System.Collections;

public class CamFollow : MonoBehaviour
{
    public static CamFollow instance;
    public GameObject target;
    public bool isShake;
    public bool isFollow;

    private Vector3 originPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
        isShake = false;
        originPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (isFollow)
        {
            FollowTarget();
        }
        else if (!isFollow)
        {
            ReturnToOriginPos();
        }


        //if (isShake)
        //{
        //    transform.position = Random.insideUnitSphere * 1f + target.transform.position;
        //}
        //else if (!isShake)
        //{
        //    this.transform.position = target.transform.position;
        //}
    }

    public IEnumerator ShakeCam()
    {
        isShake = true;
        yield return new WaitForSeconds(0.5f);
        transform.position = target.transform.position;
        isShake = false;
    }

    public void FollowTarget()
    {
        Camera.main.orthographicSize = 5f;
        transform.position = new Vector3(target.transform.position.x, originPos.y, target.transform.position.z);
    }

    public void ReturnToOriginPos()
    {
        Camera.main.orthographicSize = 10f;
        transform.position = originPos;
    }
}