using UnityEngine;

public class Boxes : MonoBehaviour
{
    public GameObject contenido;
    SpriteRenderer spriteRenderer;
    Rigidbody2D rigidbody2D;
    private Generador generador;
    public int T;

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        generador = FindFirstObjectByType<Generador>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Agarrar()
    {
        generador.InstaciarObj(transform.position.x,transform.position.y,T);
        Destroy(gameObject);
    }

    public void Depositar(GameObject d, int t)
    {
        contenido = d;
        T = t;
    }





}
