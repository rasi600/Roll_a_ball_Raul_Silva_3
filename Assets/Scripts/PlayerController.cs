
// Controla el movimiento del jugador, la recogida de objetos y muestra el progreso en pantalla.
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    // Rigidbody del jugador.
    private Rigidbody rb;
    // Velocidad a la que se mueve el jugador.
    public float speed = 0;
    // Movimiento a lo largo de los ejes X e Y.
    private float movementX;
    private float movementY;
    private int count;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public static bool jugando = true;

    // Start se llama una vez antes de la primera ejecución de Update después de que se crea el MonoBehaviour
    // Inicializa variables y oculta el mensaje de victoria.
    void Start()
    {
        // Obtiene y almacena el componente Rigidbody adjunto al jugador.
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
    }

    // Esta función se llama cuando se detecta una entrada de movimiento.
    // Recoge la entrada de movimiento del jugador.
    void OnMove(InputValue movementValue)
    {
        // Convierte el valor de entrada en un Vector2 para el movimiento.
        Vector2 movementVector = movementValue.Get<Vector2>();

        // Almacena los componentes X e Y del movimiento.
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // Actualiza el texto de la puntuación y muestra el mensaje de victoria si se recogen todos los objetos.
    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (count >= 13)
        {
            winTextObject.SetActive(true);

            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
            jugando = false;
        }   
    }

    // FixedUpdate se llama una vez por frame de tasa de frames fija.
    // Aplica el movimiento al jugador en cada frame fijo.
    void FixedUpdate()
    {
        // Crea un vector de movimiento 3D usando las entradas X e Y.
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        // Aplica fuerza al Rigidbody para mover al jugador.
        rb.AddForce(movement * speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (!jugando) return;
            Destroy(gameObject);
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "Has perdido!";
            jugando = false;
        }
        if (collision.gameObject.CompareTag("Lava"))
        {
            if (!jugando) return;
            Destroy(gameObject);
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "Te has quemado!!!";
            jugando = false;
        }
        {
            // Aquí podrías agregar lógica para cuando el jugador toque el suelo, si es necesario.
        }
    }
    // Este método se ejecuta cuando el jugador entra en contacto con un objeto trigger.
    // Si el objeto tiene la etiqueta "PickUp", lo desactiva simulando que ha sido recogido.
    // Detecta y desactiva los objetos recogibles al tocarlos, actualizando la puntuación.
    void OnTriggerEnter(Collider other) 
        {
        // Comprueba si el objeto con el que colisiona el jugador tiene la etiqueta "PickUp".
        if (other.gameObject.CompareTag("PickUp"))
        {
            // Desactiva el objeto recogido (lo hace desaparecer).
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
        }
}