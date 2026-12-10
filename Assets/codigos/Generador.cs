using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

public class Generador : MonoBehaviour
{

    //los que aparecen
    public List <GameObject> objetos;

    [SerializeField] private Timebar T;

    public TextMeshProUGUI texto;

    public AudioSource aud;
    public AudioClip Fit;
    public float time;

    public int num = 0;
    public int R = 0;
    public int RT = 0;
    public int ID_Casilla;
    //distintos tipos de objetos
    public List <GameObject> Tipo;
    public List<GameObject> Tipo_casilla;

    public List<GameObject> Bombas;

    public List<GameObject> Relojes;
    public List<GameObject> Cajas;
    public Background background;

    public GameObject Casilla;
    public Celebration Celeb;

    public bool ganar_nivel = false;

    public float range_spawn_x = 3;
    public float range_spawn_x2 = -3;
    public float range_spawn_y = 2;
    public float range_spawn_y2 = -2;
    public int nivel;

    public int puntaje = 0;

    public float ry;
    public float rx;
    public float rb;

    public static int EScore;

    // --- Control unificado de selección (Dragger o Explosive) ---
    private GameObject objetoSeleccionadoActual;
    private int maxSortingOrder = 0;
    private Camera mainCamera;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        GenerarObjetos();
        
        nivel = 0;
        texto = GameObject.Find("Score").GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {
            IntentarSeleccionarObjetoSuperior();
        }

        if (Input.GetMouseButtonUp(0) && objetoSeleccionadoActual != null)
        {
            if (objetoSeleccionadoActual.TryGetComponent(out Dragger dragger))
            {
                dragger.Soltar();
            }
            else if (objetoSeleccionadoActual.TryGetComponent(out Explosive explosive))
            {
                explosive.Soltar();
            }
            else if (objetoSeleccionadoActual.TryGetComponent(out Clock clock))
            {
                clock.Soltar();
            }
            else if(objetoSeleccionadoActual.TryGetComponent(out Boxes box))
            {
                box.Soltar();
            }

                objetoSeleccionadoActual = null;
        }


        if (ganar_nivel)
        {
            if(T != null)
            {
                puntaje = (int)(puntaje + T.tiempo);
                T.restart = true;
            }

            Celeb.ActivePS();
            aud.PlayOneShot(Fit, 0.3f);
            
            texto.text = "Puntaje:" + puntaje.ToString();
            Destruir();
            GenerarObjetos();

            background.BackgroundChange();

            nivel = nivel + 2;
            ganar_nivel=false;
        }

        if (T.End)
        {
            EScore = puntaje;

            Destruir();
            SceneManager.LoadScene("GameEnd");
        }



    }


    private void IntentarSeleccionarObjetoSuperior()
    {
        Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Collider2D[] hits = Physics2D.OverlapPointAll(mousePos);

        if (hits.Length == 0) return;

        GameObject mejorObjeto = null;
        int mayorLayer = int.MinValue;
        int mayorOrder = int.MinValue;
        float menorZ = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            // Verificar si el collider pertenece a un Dragger o a un Explosive
            Dragger dragger = hit.GetComponent<Dragger>();
            if (dragger == null) dragger = hit.GetComponentInParent<Dragger>();

            Explosive explosive = hit.GetComponent<Explosive>();
            if (explosive == null) explosive = hit.GetComponentInParent<Explosive>();

            Clock clock = hit.GetComponent<Clock>();
            if (clock == null) clock = hit.GetComponentInParent<Clock>();

            Boxes boxes = hit.GetComponent<Boxes>();
            if (boxes == null) boxes = hit.GetComponentInParent<Boxes>();

            // Determinar el GameObject raíz arrastrable (si no tiene ninguno, ignorar)
            GameObject candidato = null;
            if (dragger != null) candidato = dragger.gameObject;
            else if (explosive != null) candidato = explosive.gameObject;
            else if (clock != null) candidato = clock.gameObject;
            else if (boxes != null) candidato = boxes.gameObject;

            if (candidato == null) continue;

            ObtenerInfoOrden(candidato, out int layerVal, out int orderVal);
            float zPos = candidato.transform.position.z;

            if (layerVal > mayorLayer ||
               (layerVal == mayorLayer && orderVal > mayorOrder) ||
               (layerVal == mayorLayer && orderVal == mayorOrder && zPos < menorZ))
            {
                mayorLayer = layerVal;
                mayorOrder = orderVal;
                menorZ = zPos;
                mejorObjeto = candidato;
            }
        }

        if (mejorObjeto != null)
        {
            objetoSeleccionadoActual = mejorObjeto;
            TraerAlFrente(mejorObjeto);

            if (mejorObjeto.TryGetComponent(out Dragger d))
            {
                d.Agarrar();
            }
            else if (mejorObjeto.TryGetComponent(out Explosive e))
            {
                e.Agarrar();
            }
            else if (mejorObjeto.TryGetComponent(out Clock c))
            {
                c.Agarrar();
            }
            else if (mejorObjeto.TryGetComponent(out Boxes b))
            {
                b.Agarrar();
            }
        }
    }

    private void TraerAlFrente(GameObject obj)
    {
        ObtenerInfoOrden(obj, out _, out int ordenActual);

        if (ordenActual == maxSortingOrder && maxSortingOrder > 0) return;

        maxSortingOrder++;

        if (maxSortingOrder >= 32000)
        {
            ReordenarCapasLimpias();
            maxSortingOrder++;
        }

        AsignarSortingOrder(obj, maxSortingOrder);
    }

    private void ObtenerInfoOrden(GameObject obj, out int layerValue, out int orderInLayer)
    {
        if (obj.TryGetComponent(out SortingGroup sg))
        {
            layerValue = SortingLayer.GetLayerValueFromID(sg.sortingLayerID);
            orderInLayer = sg.sortingOrder;
            return;
        }

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = obj.GetComponentInParent<SpriteRenderer>();

        if (sr != null)
        {
            layerValue = SortingLayer.GetLayerValueFromID(sr.sortingLayerID);
            orderInLayer = sr.sortingOrder;
            return;
        }

        layerValue = 0;
        orderInLayer = 0;
    }

    private void AsignarSortingOrder(GameObject obj, int nuevoOrden)
    {
        if (obj.TryGetComponent(out SortingGroup sg))
        {
            sg.sortingOrder = nuevoOrden;
            return;
        }

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = obj.GetComponentInParent<SpriteRenderer>();

        if (sr != null)
        {
            sr.sortingOrder = nuevoOrden;
        }
    }

    private void ReordenarCapasLimpias()
    {
        objetos.RemoveAll(item => item == null);
        objetos.Sort((a, b) =>
        {
            ObtenerInfoOrden(a, out _, out int ordenA);
            ObtenerInfoOrden(b, out _, out int ordenB);
            return ordenA.CompareTo(ordenB);
        });

        for (int i = 0; i < objetos.Count; i++)
        {
            AsignarSortingOrder(objetos[i], i + 1);
        }

        maxSortingOrder = objetos.Count;
    }


    public void AddTime()
    {
        T.AddTime();
    }


    public void GenerarExplosivos()
    {
       

        if ((nivel > 10))
        {
            for (int i = 0; (i <= (nivel / 6) ); i++)
            {
                ry = Random.Range(range_spawn_y2, range_spawn_y);
                rx = Random.Range(range_spawn_x2, range_spawn_x);
                RT = Random.Range(0, 3);


                GameObject objeto = Instantiate(Bombas[RT], new Vector3(rx, ry, 0), Quaternion.identity);

                maxSortingOrder++;
                AsignarSortingOrder(objeto, maxSortingOrder);


                objetos.Add(objeto);
            }
        }
    }

    public void GenerarRelojes()
    {
        if ((nivel > 12))
        {
            for (int i = 0; (i <= (nivel / 10)); i++)
            {
                ry = Random.Range(range_spawn_y2, range_spawn_y);
                rx = Random.Range(range_spawn_x2, range_spawn_x);
                RT = Random.Range(0, 3);


                GameObject objeto = Instantiate(Relojes[RT], new Vector3(rx, ry, 0), Quaternion.identity);


                objetos.Add(objeto);
            }
        }
    }
    public void GenerarObjetos()
    {

        maxSortingOrder = 0;

        //generacion de objetos regulares con cantidad dependiendo de nivel
        for (int i = 0; i < 10 + (nivel * 1.2); i++)
        {


            ry = Random.Range(range_spawn_y2, range_spawn_y);
            rx = Random.Range(range_spawn_x2, range_spawn_x);
            RT = Random.Range(0, 23);
            rb = Random.Range(0, 3);

            if (i == 0) 
            {
                
                Casilla = Instantiate(Tipo_casilla[RT], new Vector3(0, -4, 0), Quaternion.identity); ;
               
                ID_Casilla = RT;
            }
            else
            {

                
                if (ID_Casilla == 0 && RT == ID_Casilla) 
                {

                    RT = RT + 1;

                }
                else if(ID_Casilla == 2 && RT == ID_Casilla)
                {
                    RT = RT - 1;
                }
                else if(ID_Casilla == RT)
                {
                    RT = RT - 1;
                }

                

            }


            if (rb == 0)
            {
                int ranBox = Random.Range(0, 3);

                GameObject objeto = Instantiate(Cajas[ranBox], new Vector3(rx, ry, 0), Quaternion.identity);
                objeto.GetComponent<Boxes>().Depositar(Tipo[RT], RT);

                maxSortingOrder++;
                AsignarSortingOrder(objeto, maxSortingOrder);


                objetos.Add(objeto);

            }
            else
            {

                // GameObject objeto = Instantiate(Tipo[RT], new Vector3(rx, ry, 0), Quaternion.identity);
                //maxSortingOrder++;
                //AsignarSortingOrder(objeto, maxSortingOrder);


                //objetos.Add(objeto);
                InstaciarObj(rx,ry,RT);
            
            }

            //aqui poner una caja encima

            //if(rb == 0)
            //{
            //    GameObject caja = Instantiate(Cajas[0], new Vector3(rx, ry, 0), Quaternion.identity);
            //    caja.GetComponent<Boxes>().Depositar(objeto.GetComponent<Dragger>());
            //    AsignarSortingOrder(caja, maxSortingOrder++);
            //}



        }

        GenerarExplosivos();

        GenerarRelojes();
    }


    public void Destruir() 
    {
        objetoSeleccionadoActual = null;

        for (int i = objetos.Count - 1; i >= 0; i--)
        {
            if(objetos[i] != null)
            {
                Destroy(objetos[i]);
                objetos.RemoveAt(i);
            }
           
        }

        Destroy(Casilla);

    }

    public void InstaciarObj(float x,float y, int t)
    {

        
       
        
        GameObject objeto = Instantiate(Tipo[t], new Vector3(x, y, 0), Quaternion.identity);
        maxSortingOrder++;
        AsignarSortingOrder(objeto, maxSortingOrder);


        objetos.Add(objeto);
        
    }






}
