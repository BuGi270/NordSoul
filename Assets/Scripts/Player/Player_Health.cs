using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Health : MonoBehaviour
{
    [SerializeField] private GameObject health_icon;
    [SerializeField] Transform healthField;
    List<GameObject> healthIcons = new List<GameObject>();

    [SerializeField] Rigidbody2D Rigidbody;
    [SerializeField] Material White;
    [SerializeField] Material Normal;
    [SerializeField] SpriteRenderer Player_Sprite;
    [SerializeField] GameObject gameovertext;

    public int health = 3;
    int health_index = 0;

    private void Start()
    {
        gameovertext.SetActive(false);
    }
    void Update()
    {


        if (health_index < health)
            while (healthIcons.Count < health)
            {
                GameObject icon = Instantiate(health_icon, healthField);
                healthIcons.Add(icon);
            }
        while (healthIcons.Count > health)
        {
            GameObject icon = healthIcons[healthIcons.Count - 1];
            healthIcons.RemoveAt(healthIcons.Count - 1);
            Destroy(icon);
        }

        if (Input.GetKeyDown(KeyCode.P))
            health++;
    }
    public void Damage(int damage)
    {
        health -= damage;
        StartCoroutine(DamageEffect());
        if (health == 0)
        {
            Dead();
        }
    }
    private void Dead()
    {
        Player_Sprite.color = Color.red;
        gameovertext.SetActive(true);
        Time.timeScale = 0f;
    }

    IEnumerator DamageEffect()
    {
        Player_Sprite.material = White;
        Rigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
        yield return new WaitForSeconds(0.2f);
        Rigidbody.constraints = RigidbodyConstraints2D.None;
        Rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
        Player_Sprite.material = Normal;
    }
}
