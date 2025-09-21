using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class Entrance : MonoBehaviour
{
    public Transform loc;
    public Transform boss;
    public CinemachineVirtualCamera virtualCamera;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        StartCoroutine(xd());
    }
    IEnumerator xd()
    {
        virtualCamera.m_Lens.OrthographicSize = 2f;
        virtualCamera.Follow = boss;
        yield return new WaitForSeconds(2f);

        virtualCamera.Follow = loc;
        virtualCamera.m_Lens.OrthographicSize = 6f;

    }
}
