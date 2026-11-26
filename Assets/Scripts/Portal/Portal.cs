using UnityEngine;

/// <summary>
/// Portal exit point - player wins when entering this trigger after collecting all crystals
/// </summary>
public class Portal : MonoBehaviour
{
    [Header("Portal Settings")]
    [SerializeField] private float portalRadius = 2f;
    [SerializeField] private bool isActive = false;

    private Collider portalCollider;
    private ParticleSystem[] particleSystems;
    private Animator portalAnimator;

    private void Start()
    {
        // Get or create collider (trigger)
        portalCollider = GetComponent<Collider>();
        if (portalCollider == null)
        {
            SphereCollider sphere = gameObject.AddComponent<SphereCollider>();
            sphere.radius = portalRadius;
            sphere.isTrigger = true;
            portalCollider = sphere;
            Debug.Log("[Portal] SphereCollider created");
        }
        else
        {
            portalCollider.isTrigger = true;
        }

        portalCollider.isTrigger = true;

        // Get all particle systems in children
        particleSystems = GetComponentsInChildren<ParticleSystem>();
        Debug.Log($"[Portal] Found {particleSystems.Length} particle systems");

        // Get Animator if present
        portalAnimator = GetComponentInChildren<Animator>();
        if (portalAnimator != null)
        {
            Debug.Log("[Portal] Animator found on Thundercloud");
        }
    }

    private void Update()
    {
        // Check whether the portal is active and still visible
        if (!isActive) return;

        if (particleSystems != null)
        {
            foreach (var ps in particleSystems)
            {
                if (ps != null && !ps.isPlaying)
                {
                    ps.Play();
                    Debug.Log("[Portal] Particle system перезапущена");
                }
            }
        }

        if (portalAnimator != null)
        {
            if (!portalAnimator.enabled)
            {
                portalAnimator.enabled = true;
                Debug.Log("[Portal] Animator перезапущений");
            }

            AnimatorStateInfo stateInfo = portalAnimator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.normalizedTime >= 0.99f && !stateInfo.loop)
            {
                portalAnimator.Rebind();
                Debug.Log("[Portal] Animator анімація перезапущена (закінчилась)");
            }
        }

        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
            Debug.Log("[Portal] Portal GameObject перезапущений");
        }
    }

    public void SetPortalActive(bool active)
    {
        isActive = active;

        if (active)
        {
            gameObject.SetActive(true);
            Debug.Log("[Portal] 🌀 ПОРТАЛ АКТИВОВАНИЙ!");

            particleSystems = GetComponentsInChildren<ParticleSystem>();
            Debug.Log($"[Portal] Found {particleSystems.Length} particle systems");

            foreach (var ps in particleSystems)
            {
                if (ps != null)
                {
                    var main = ps.main;
                    main.loop = true;
                    ps.Play();
                }
            }

            if (portalAnimator != null)
            {
                portalAnimator.enabled = true;
                portalAnimator.SetBool("Loop", true);

                portalAnimator.Rebind();

                Debug.Log("[Portal] Animator анімація запущена і зациклена");
            }
        }
        else
        {
            Debug.Log("[Portal] 💤 Портал деактивований");

            if (particleSystems != null)
            {
                foreach (var ps in particleSystems)
                {
                    if (ps != null)
                        ps.Stop();
                }
            }

            if (portalAnimator != null)
            {
                portalAnimator.enabled = false;
            }

            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("[Portal] 🎉 ГРАВЕЦЬ ВИЙШОВ! ВИ ВИГРАЛИ!");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PortalEntered();
            }
        }
    }

    private void OnDrawGizmos()
    {
        // Draw portal radius in editor
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, portalRadius);
    }
}
