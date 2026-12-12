using UnityEngine;

// Déplace le vaisseau avec le joystick virtuel et l'empêche de sortir de l'écran.
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [SerializeField] private VirtualJoystick joystick;
    [SerializeField] private float speed = 8f;
    [SerializeField] private float acceleration = 60f;    // vitesse gagnée (ou perdue) par seconde : plus c'est grand, plus c'est nerveux
    [SerializeField] private float edgePadding = 0.4f;     // demi-taille du vaisseau, pour qu'il reste entier à l'écran
    [SerializeField] private float hitboxRadius = 0.15f;   // plus petite que le sprite (norme du bullet hell)
    [SerializeField] private float bottomHudMargin = 2.5f; // hauteur du HUD en bas de l'écran : le vaisseau reste au-dessus

    private Vector2 position;
    private Vector2 velocity;   // vitesse actuelle du vaisseau
    private Vector2 startPosition;

    public Vector2 Position
    {
        get { return position; }
    }

    public float HitboxRadius
    {
        get { return hitboxRadius; }
    }

    private void Awake()
    {
        Instance = this;
        position = transform.position;
        startPosition = position;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Appelé à chaque fois que GameRoot est activé : le vaisseau revient à sa place de départ.
    private void OnEnable()
    {
        position = startPosition;
        transform.position = position;
        velocity = Vector2.zero;
    }

    // Remet tout le joueur à zéro : position, PV, jauge de la bombe, tir.
    // Utilisé par le GameManager quand une nouvelle partie commence alors que le Player est resté allumé.
    public void ResetForNewGame()
    {
        position = startPosition;
        transform.position = position;
        velocity = Vector2.zero;

        PlayerHealth health = GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.ResetHealth();
        }

        PlayerSpecialAttack special = GetComponent<PlayerSpecialAttack>();
        if (special != null)
        {
            special.ResetCharge();
        }

        PlayerShooter shooter = GetComponent<PlayerShooter>();
        if (shooter != null)
        {
            shooter.ResetShooter();
        }
    }

    // En pause, Time.timeScale = 0 donc Time.deltaTime = 0 : le vaisseau ne bouge plus.
    private void Update()
    {
        float deltaTime = Time.deltaTime;

        // Vitesse voulue par le joystick.
        Vector2 targetVelocity = joystick.Direction * speed;

        // Au lieu de prendre cette vitesse d'un coup (ce qui donne des à-coups dans les virages),
        // on s'en rapproche progressivement : le vaisseau accélère, freine et tourne en douceur.
        velocity = Vector2.MoveTowards(velocity, targetVelocity, acceleration * deltaTime);

        position += velocity * deltaTime;

        float minX = ScreenBounds.Min.x + edgePadding;
        float maxX = ScreenBounds.Max.x - edgePadding;
        float minY = ScreenBounds.Min.y + bottomHudMargin + edgePadding;
        float maxY = ScreenBounds.Max.y - edgePadding;

        // Contre un bord, on annule la vitesse vers ce bord : sinon le vaisseau "colle" au mur
        // et met du temps à repartir dans l'autre sens.
        if (position.x < minX || position.x > maxX)
        {
            velocity.x = 0f;
        }

        if (position.y < minY || position.y > maxY)
        {
            velocity.y = 0f;
        }

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        transform.position = position;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, hitboxRadius);
    }
}
