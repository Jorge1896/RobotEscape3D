using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class BossController : MonoBehaviour
{
    [Header("Jefe final")]
    public int vidaMaxima = 600;
    public int vida = 600;
    public float velocidad = 2.2f;
    public int danioContacto = 25;
    public bool Derrotado { get; private set; }

    private Transform objetivo;
    private GameManager juego;
    private Rigidbody rb;
    private float proximoDanio;
    private Material materialBlindaje;
    private Material materialNucleo;

    public float VidaNormalizada => vidaMaxima <= 0 ? 0f : Mathf.Clamp01((float)vida / vidaMaxima);

    public static BossController Crear(GameManager manager, Transform jugador, Vector3 posicion)
    {
        GameObject raiz = new GameObject("JEFE FINAL - GUARDIAN DEL REACTOR");
        raiz.transform.position = posicion;
        BossController boss = raiz.AddComponent<BossController>();
        boss.juego = manager;
        boss.objetivo = jugador;
        boss.ConstruirModelo();
        return boss;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 8f;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        CapsuleCollider cuerpo = GetComponent<CapsuleCollider>();
        cuerpo.center = new Vector3(0f, 1.45f, 0f);
        cuerpo.height = 2.9f;
        cuerpo.radius = .85f;
    }

    private void ConstruirModelo()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        materialBlindaje = new Material(shader);
        materialBlindaje.color = new Color(.12f, .16f, .19f);
        materialNucleo = new Material(shader);
        materialNucleo.color = new Color(1f, .12f, .025f);
        if (materialNucleo.HasProperty("_EmissionColor"))
        {
            materialNucleo.EnableKeyword("_EMISSION");
            materialNucleo.SetColor("_EmissionColor", new Color(1f, .035f, .005f) * 2.5f);
        }

        Pieza("Torso blindado", new Vector3(0f, 1.55f, 0f), new Vector3(1.65f, 1.65f, 1.05f), materialBlindaje);
        Pieza("Cabeza", new Vector3(0f, 2.55f, .05f), new Vector3(.95f, .65f, .8f), materialBlindaje);
        Pieza("Visor rojo", new Vector3(0f, 2.58f, .47f), new Vector3(.68f, .14f, .08f), materialNucleo);
        Pieza("Nucleo expuesto", new Vector3(0f, 1.58f, .57f), new Vector3(.48f, .48f, .12f), materialNucleo);
        foreach (float lado in new[] { -1f, 1f })
        {
            Pieza("Hombro", new Vector3(lado * 1.02f, 2.05f, 0f), new Vector3(.58f, .65f, .7f), materialBlindaje);
            Pieza("Brazo", new Vector3(lado * 1.08f, 1.35f, .05f), new Vector3(.42f, 1.05f, .48f), materialBlindaje);
            Pieza("Pierna", new Vector3(lado * .48f, .48f, 0f), new Vector3(.48f, .95f, .58f), materialBlindaje);
        }
    }

    private void Pieza(string nombre, Vector3 posicion, Vector3 escala, Material material)
    {
        GameObject pieza = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pieza.name = nombre;
        pieza.transform.SetParent(transform, false);
        pieza.transform.localPosition = posicion;
        pieza.transform.localScale = escala;
        Collider col = pieza.GetComponent<Collider>();
        if (col != null) Destroy(col);
        pieza.GetComponent<Renderer>().sharedMaterial = material;
    }

    private void FixedUpdate()
    {
        if (Derrotado || objetivo == null || (juego != null && !juego.EnJuego))
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        Vector3 direccion = objetivo.position - transform.position;
        direccion.y = 0f;
        Vector3 movimiento = direccion.sqrMagnitude > 2.4f ? direccion.normalized * velocidad : Vector3.zero;
        rb.linearVelocity = new Vector3(movimiento.x, rb.linearVelocity.y, movimiento.z);
        if (movimiento.sqrMagnitude > .01f)
            rb.MoveRotation(Quaternion.LookRotation(movimiento));
    }

    private void OnCollisionStay(Collision collision)
    {
        if (Derrotado || Time.time < proximoDanio) return;
        PlayerHealth jugador = collision.gameObject.GetComponent<PlayerHealth>();
        if (jugador == null) return;
        jugador.RecibirDanio(danioContacto);
        proximoDanio = Time.time + 1.1f;
    }

    public void RecibirDanio(int cantidad)
    {
        if (Derrotado || cantidad <= 0) return;
        vida = Mathf.Max(0, vida - cantidad);
        VisualEffects.Explosion(transform.position + Vector3.up * 1.5f, new Color(1f, .16f, .035f), 12);
        if (vida <= 0) Morir();
    }

    private void Morir()
    {
        if (Derrotado) return;
        Derrotado = true;
        rb.linearVelocity = Vector3.zero;
        VisualEffects.Explosion(transform.position + Vector3.up * 1.4f, new Color(1f, .28f, .04f), 70);
        if (juego != null) juego.RegistrarDerrotaJefe();
        Destroy(gameObject, .15f);
        Destroy(materialBlindaje);
        Destroy(materialNucleo);
    }
}
