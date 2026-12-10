using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class BossProjectile : MonoBehaviour
{
    private int danio;
    private float tiempoVida = 5f;
    private bool impacto;

    public static void Crear(Vector3 posicion, Vector3 direccion, float velocidad, int danio, GameObject propietario)
    {
        GameObject proyectil = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        proyectil.name = "Proyectil del Guardian";
        proyectil.transform.position = posicion;
        proyectil.transform.localScale = Vector3.one * .32f;

        Renderer renderer = proyectil.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = new Color(1f, .12f, .025f);
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", new Color(1f, .04f, .01f) * 3f);
        }
        renderer.material = material;

        Rigidbody rb = proyectil.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.mass = .15f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.isKinematic = false;
        rb.detectCollisions = true;
        rb.linearVelocity = direccion.normalized * velocidad;
        rb.WakeUp();

        BossProjectile comportamiento = proyectil.AddComponent<BossProjectile>();
        comportamiento.danio = danio;

        Collider colProyectil = proyectil.GetComponent<Collider>();
        Collider[] colPropietario = propietario.GetComponentsInChildren<Collider>();
        foreach (Collider col in colPropietario)
            Physics.IgnoreCollision(colProyectil, col);

        Destroy(material, 6f);
    }

    private void Update()
    {
        tiempoVida -= Time.deltaTime;
        if (tiempoVida <= 0f) Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (impacto) return;
        PlayerHealth jugador = collision.collider.GetComponentInParent<PlayerHealth>();
        if (jugador != null)
        {
            impacto = true;
            jugador.RecibirDanio(danio);
            Destroy(gameObject);
            return;
        }

        if (!collision.collider.isTrigger && !collision.collider.GetComponentInParent<BossController>())
        {
            impacto = true;
            Destroy(gameObject);
        }
    }
}