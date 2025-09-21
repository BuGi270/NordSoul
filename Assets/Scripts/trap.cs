using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

public class trap : MonoBehaviour
{
    [SerializeField] Player_Health pl;
    [SerializeField] SpriteRenderer cc;

    bool trigger;
    private void Start()
    {
        StartCoroutine(Attack());
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        trigger = true;
        
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        trigger = false;
    }
    IEnumerator Attack()
    {

        cc.color = Color.white;
        yield return new WaitForSeconds(2f);
        cc.color = Color.red;
        if (trigger)
        pl.Damage(1);
        yield return new WaitForSeconds(1f);
        StartCoroutine(Attack());
    }
}
