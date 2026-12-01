using UnityEngine;
using UnityEngine.InputSystem;

public class Luciernaga : MonoBehaviour
{
    [SerializeField] private float velocidad = 4f;
    [SerializeField] private Sprite spriteFarolEncencenido;
    [SerializeField] private AudioClip SonidoLlegada;

    private bool llego = false;
    private Vector2 direccion;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private AudioSource audioSrc;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSrc = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        float x = 0f;
        float y = 0f;

        if(Keyboard.current.aKey.isPressed) x -= 1f;
        if(Keyboard.current.dKey.isPressed) x += 1f;
        if(Keyboard.current.sKey.isPressed) y -= 1f;
        if(Keyboard.current.wKey.isPressed) y += 1f;

        direccion = new Vector2(x, y).normalized;

        if(x < 0)
            sr.flipX = true;
        else if (x > 0)
            sr.flipX = false;    
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direccion * velocidad;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if(otro.CompareTag("Farol") && !llego)
        {
            llego = true;

            SpriteRenderer srFarol = otro.GetComponent<SpriteRenderer>();
            if (srFarol != null && spriteFarolEncencenido != null)
            {
                srFarol.sprite = spriteFarolEncencenido;
            }

            if (SonidoLlegada != null)
            {   
                audioSrc.PlayOneShot(SonidoLlegada);
            }

            Debug.Log("Lumi ha llegado a casa");
        }
    }
}
