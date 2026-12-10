using UnityEngine;

public class LoopMusic : MonoBehaviour
{

    public AudioSource source;
    public AudioClip M1;
    public AudioClip M2;

    bool changed = false;
    private Generador generador;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        generador = FindFirstObjectByType<Generador>();
        source.clip = M1;
        source.loop = true;
        source.PlayScheduled(AudioSettings.dspTime); // sample-accurate start
    }

    // Update is called once per frame
    void Update()
    {



        if(generador.nivel >= 20 && changed == false)
        {
            
            source.clip = M2;
            source.loop = true;
            source.PlayScheduled(AudioSettings.dspTime); // sample-accurate start
            changed = true;
        }
    }
}
