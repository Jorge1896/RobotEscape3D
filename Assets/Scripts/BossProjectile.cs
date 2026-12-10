using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class BossProjectile : MonoBehaviour
{
    private int danio;
    private float tiempoVida = 8f;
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

        // Evita que los cinco proyectiles del abanico choquen entre sí al nacer juntos.
        BossProjectile[] proyectilesExistentes = FindObjectsByType<BossProjectile>(FindObjectsSortMode.None);
        foreach (BossProjectile otro in proyectilesExistentes)
        {
            if (otro == comportamiento) continue;
            Collider otroCollider = otro.GetComponent<Collider>();
            if (otroCollider != null)
                Physics.IgnoreCollision(colProyectil, otroCollider);
        }

        // El proyectil tampoco debe chocar con el propio jefe.
        Collider[] colPropietario = propietario.GetComponentsInChildren<Collider>();
        foreach (Collider col in colPropietario)
            Physics.IgnoreCollision(colProyectil, col);

        Debug.Log("Proyectil del Guardian creado. Dirección: " + direccion.normalized);

        Destroy(material, 9f);
    }

    private void Update()
    {
        tiempoVida -= Time.deltaTime;
        if (tiempoVida <= 0f) Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        ResolverImpacto(collision.collider);
    }

    // Algunos elementos del escenario pueden utilizar colliders configurados como Trigger.
    private void OnTriggerEnter(Collider otro)
    {
        ResolverImpacto(otro);
    }

    private void ResolverImpacto(Collider otro)
    {
        if (impacto || otro == null) return;

        // No debe dañarse a sí mismo ni desaparecer al rozar otro proyectil del abanico.
        if (otro.GetComponentInParent<BossController>() != null ||
            otro.GetComponentInParent<BossProjectile>() != null)
            return;

        PlayerHealth jugador = otro.GetComponentInParent<PlayerHealth>();
        if (jugador != null)
        {
            impacto = true;
            jugador.RecibirDanio(danio);
            Destroy(gameObject);
            return;
        }

        // Cualquier otro collider pertenece al escenario: pared, suelo u obstáculo.
        impacto = true;
        Destroy(gameObject);
    }
}