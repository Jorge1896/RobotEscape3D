using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class GrenadeProjectile : MonoBehaviour
{
    private int danio = 100;
    private float radio = 4.5f;
    private float tiempoDetonacion = 1.25f;
    private bool detonada;

    public static void Lanzar(Vector3 origen, Vector3 objetivo, int danio, float radio, float tiempoDetonacion)
    {
        GameObject granada = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        granada.name = "Granada del jugador";
        granada.transform.position = origen;
        granada.transform.localScale = Vector3.one * .42f;

        Renderer renderer = granada.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = new Color(.95f, .32f, .06f);
        renderer.material = material;

        Rigidbody rb = granada.AddComponent<Rigidbody>();
        rb.mass = .65f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        GrenadeProjectile comportamiento = granada.AddComponent<GrenadeProjectile>();
        comportamiento.danio = danio;
        comportamiento.radio = radio;
        comportamiento.tiempoDetonacion = tiempoDetonacion;

        Vector3 diferencia = objetivo - origen;
        float duracionVuelo = Mathf.Max(.45f, tiempoDetonacion * .82f);
        Vector3 velocidadInicial = (diferencia - .5f * Physics.gravity * duracionVuelo * duracionVuelo) / duracionVuelo;
        velocidadInicial = Vector3.ClampMagnitude(velocidadInicial, 18f);
        rb.linearVelocity = velocidadInicial;

        Destroy(material, tiempoDetonacion + 2f);
        comportamiento.StartCoroutine(comportamiento.EsperarYExplotar());
    }

    private IEnumerator EsperarYExplotar()
    {
        yield return new WaitForSeconds(tiempoDetonacion);
        Explotar();
    }

    private void Explotar()
    {
        if (detonada) return;
        detonada = true;

        Vector3 centro = transform.position;
        VisualEffects.Explosion(centro, new Color(1f, .38f, .06f), 55);

        Collider[] impactos = Physics.OverlapSphere(centro, radio, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        HashSet<EnemyController> enemigos = new HashSet<EnemyController>();
        HashSet<BossController> jefes = new HashSet<BossController>();

        foreach (Collider impacto in impactos)
        {
            EnemyController enemigo = impacto.GetComponentInParent<EnemyController>();
            if (enemigo != null && enemigos.Add(enemigo))
                enemigo.RecibirDanio(danio);

            BossController jefe = impacto.GetComponentInParent<BossController>();
            if (jefe != null && jefes.Add(jefe))
                jefe.RecibirDanio(danio);
        }

        Destroy(gameObject);
    }
}