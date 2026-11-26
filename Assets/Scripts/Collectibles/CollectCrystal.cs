using UnityEngine;

/// <summary>
/// A crystal to collect. It spins; when touched, it disappears and points are added.
/// VFX: Levitating particles + gathering effect
/// </summary>
public class CollectCrystal : MonoBehaviour
{
    [Header("Rotation")]

    [Header("Collection Effect")]
    [SerializeField] private float collectScaleDuration = 0.15f;

    [Header("VFX")]
    [SerializeField] private ParticleSystem idleParticles;
    private ParticleSystem collectionParticles;

    private bool isCollected = false;

    [Header("Levitation")]
    [SerializeField] private float levitationHeight = 0.3f;
    [SerializeField] private float levitationSpeed = 1.5f;
    [SerializeField] private float rotationSpeed = 60f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;

        if (idleParticles == null)
        {
            idleParticles = CreateIdleParticles();
        }
    }

    private ParticleSystem CreateIdleParticles()
    {
        GameObject psObj = new GameObject("IdleParticles");
        psObj.transform.SetParent(transform);
        psObj.transform.localPosition = Vector3.zero;

        ParticleSystem ps = psObj.AddComponent<ParticleSystem>();

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.startLifetime = 1f;
        main.startSize = 0.1f;
        main.startColor = new Color(0.85f, 0.05f, 0.25f, 1.0f); // Ruby red

        var emission = ps.emission;
        emission.rateOverTime = 10f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.5f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        Color rubyColor = new Color(0.85f, 0.05f, 0.25f, 1.0f);
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(rubyColor, 0.0f), new GradientColorKey(rubyColor, 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) }
        );
        colorOverLifetime.color = gradient;

        ps.Play();

        Debug.Log("[Crystal] Idle particles created");
        return ps;
    }

    private void Update()
    {
        if (isCollected) return;

        float newY = startPosition.y + Mathf.Sin(Time.time * levitationSpeed) * levitationHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            isCollected = true;

            if (idleParticles != null)
                idleParticles.Stop();

            Collect();
        }
    }

    private void Collect()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AddCrystal();

        Debug.Log($"[Crystal] Collected! Total: {GameManager.Instance?.CrystalCount}");

        CreateCollectionEffect();

        StartCoroutine(CollectAnimation());
    }

    private void CreateCollectionEffect()
    {
        GameObject psObj = new GameObject("CollectionEffect");
        psObj.transform.position = transform.position;

        collectionParticles = psObj.AddComponent<ParticleSystem>();

        collectionParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = collectionParticles.main;
        main.loop = false;
        main.startLifetime = 0.8f;
        main.startSize = 0.15f;
        main.startColor = Color.yellow;

        var emission = collectionParticles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 30) });

        var shape = collectionParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.3f;

        var velocity = collectionParticles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.y = new ParticleSystem.MinMaxCurve(2f);

        var colorOverLifetime = collectionParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.yellow, 0.0f), new GradientColorKey(Color.yellow, 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) }
        );
        colorOverLifetime.color = gradient;

        collectionParticles.Play();

        Destroy(psObj, 1.5f);

        Debug.Log("[Crystal] Collection effect created");
    }

    private System.Collections.IEnumerator CollectAnimation()
    {
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;

        while (elapsed < collectScaleDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / collectScaleDuration;

            float scale = Mathf.Lerp(1f, 0f, t);
            transform.localScale = startScale * scale;
            yield return null;
        }

        Destroy(gameObject);
    }
}
