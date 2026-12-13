using UnityEngine;
using UnityEngine.Events;

// Logique générale de la partie : réglages au lancement et fin de partie.
// Il est sur l'objet Managers. L'UI allume Managers pour lancer une partie et l'éteint pour l'arrêter.
// Chaque script de la logique se remet à zéro quand il est rallumé (OnEnable).
// La pause se fait aussi côté UI, avec Time.timeScale dans les boutons.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int targetFrameRate = 60;

    // Optionnel : si le champ est vide, on utilise PlayerController.Instance.
    [SerializeField] private PlayerController player;

    [Header("Liens avec l'UI (à remplir dans l'Inspector, comme le On Click d'un bouton)")]
    // Exemple : glisser EndGamePanel et choisir GameObject > SetActive (coché).
    [SerializeField] private UnityEvent onGameOver;

    private bool isGameOver;

    public bool IsGameOver
    {
        get { return isGameOver; }
    }

    private void Awake()
    {
        Instance = this;

        // Sur Android, Unity est limité à 30 FPS par défaut : on force 60.
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFrameRate;
    }

    // Appelé à chaque fois que les Managers sont rallumés : nouvelle partie.
    private void OnEnable()
    {
        isGameOver = false;

        // Si la partie précédente s'est arrêtée pendant une pause, le temps était resté figé.
        Time.timeScale = 1f;

        // Si le Player est resté allumé depuis la partie précédente, son OnEnable ne sera pas rappelé :
        // on le remet à zéro nous-mêmes. (S'il est éteint, il se remettra à zéro tout seul en s'allumant.)
        PlayerController target = player;
        if (target == null)
        {
            target = PlayerController.Instance;
        }

        if (target != null && target.gameObject.activeInHierarchy)
        {
            target.ResetForNewGame();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Appelé par PlayerHealth quand les PV tombent à 0.
    // On fige le temps, puis l'UI reçoit l'event GameOver et affiche l'écran de fin.
    public void TriggerGameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        // La partie est finie : on fige le jeu et on prévient l'UI (écran de fin) EN PREMIER.
        // Comme ça, même si un autre script plante après, l'écran de fin s'affiche quand même.
        Time.timeScale = 0f;
        onGameOver?.Invoke();

        int score = 0;
        int bestScore = 0;
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.SaveBestScore();
            score = ScoreManager.Instance.Score;
            bestScore = ScoreManager.Instance.BestScore;
        }

        // UINavigationLink écoute cet event et affiche EndGamePanel.
        GameEvents.RaiseGameOver(score, bestScore);

        // Statistiques d'apparition pour le README.
        Debug.Log(SpawnStats.BuildReport());
    }
}
