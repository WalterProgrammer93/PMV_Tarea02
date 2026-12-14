using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveForce = 5f;
    public float maxSpeed = 50f;
    private Rigidbody rb;

    [Header("Audio")]
    public AudioClip sonidoPaso;
    public float intervaloPasos = 0.4f;
    public KeyCode teclaAudio = KeyCode.Space;
    private AudioSource audioSource;
    private float temporizador;
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        temporizador = intervaloPasos;
    }

    // Update is called once per frame
    void Update()
    {
        Mover();
        ComprobarAudio();
    }

    void Mover() {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direccion = new Vector3(h, 0, v) * megaForce;
        bool estaMoviendose = direccio.magnitude > 0.1f;

        if (estaMoviendose) {
            transform.Translate(direccion * moveSpeed * Time.deltaTime, Space.World);
            temporizador += Time.deltaTime;
            
            if (temporizador >= intervaloPasos) {
                if (sonidoPaso != null) {
                    audioSource.PlayOneShot(sonidoPaso);
                }
                temporizador = 0f;
            }
        } else {
            temporizador = intervaloPasos;
        }
		rb.AddForce(force, ForceMode.Force);
        
    }

    void ComprobarAudio() {
        if (Input.GetKeyDown(teclaAudio)) {
            audioSource.Play();
        }
    }
}
