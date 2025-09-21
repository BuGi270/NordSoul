using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class time : MonoBehaviour
{
    [SerializeField] private Text text;
    public float test;
    

    // Update is called once per frame
    void Update()
    {
        test += 1 * Time.deltaTime;
        text.text = test.ToString();
    }
    public bool Wait(float seconds)
    {
        float s_time = test;

        if (test - s_time >= seconds)
            return true;
        else
            return false;
    }
}
