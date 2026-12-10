using System.Globalization;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Timebar : MonoBehaviour
{

    public UnityEngine.UI.Image relleno;
    public float maxtime;
    public float tiempo;

    public bool restart = false;
    public bool End = false;

    public int timeToAdd = 10;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxtime = 60;
        tiempo = 60;
    }

    // Update is called once per frame
    void Update()
    {
        tiempo -= Time.deltaTime;

        relleno.fillAmount = tiempo / maxtime;

        if (restart)
        {
            restore();
            restart = false;
        }

        if(tiempo <= 0)
        {
            End = true;
        }

    }

    public void AddTime()
    {
        if ((timeToAdd + tiempo) > maxtime)
        {
            tiempo = maxtime;
        }
        else
        {
            tiempo = tiempo + timeToAdd;
        }
    }
  
    public void restore()
    {

        if(maxtime > 15)
        {
            maxtime = maxtime - 2;
        }
        

        tiempo = maxtime;
    }







}
