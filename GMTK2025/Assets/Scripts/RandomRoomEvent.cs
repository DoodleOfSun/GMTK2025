using System.Collections.Generic;
using UnityEngine;

public class RandomRoomEvent : MonoBehaviour
{
    public List<GameObject> eventObjectList;
    private int eventIndex;
    private bool isEventActive = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitNewLoop();
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.Instance.roomNodeIndex == 0 && Player.Instance.loopCount != 3 && Player.Instance.loopCount != 0 && !isEventActive)
        {
            isEventActive = true;
            InitNewLoop();
        }

        if (Player.Instance.roomNodeIndex == 5)
        {
            isEventActive = false;
        }
    }

    private void InitNewLoop()
    {
        eventIndex = Random.Range(0, eventObjectList.Count);
        Instantiate(eventObjectList[eventIndex], this.transform);
    }
}