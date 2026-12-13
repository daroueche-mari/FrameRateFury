using UnityEngine;
using UnityEngine.Events;

// Calcule les FPS en faisant la moyenne sur une courte période (plus lisible qu'une valeur par frame).
// Envoie aussi au HUD le nombre d'entités actives (ennemis + balles), demandé par le sujet.
public class FpsCounter : MonoBehaviour
{
    [SerializeField] private float sampleDuration = 0.5f;

    [Header("Liens avec l'UI (à remplir dans l'Inspector)")]
    [SerializeField] private string fpsPrefix = "FPS : ";
    [SerializeField] private UnityEvent<string> onFpsText;
    [SerializeField] private string entitiesPrefix = "ENTITÉS : ";
    [SerializeField] private UnityEvent<string> onEntitiesText;

    private static float currentFps;

    private int frameCount;
    private float elapsed;

    public static float CurrentFps
    {
        get { return currentFps; }
    }

    private void Update()
    {
        // unscaledDeltaTime : continue de compter même quand le jeu est en pause (timeScale = 0).
        frameCount++;
        elapsed += Time.unscaledDeltaTime;

        if (elapsed >= sampleDuration)
        {
            currentFps = frameCount / elapsed;
            frameCount = 0;
            elapsed = 0f;

            // Le texte n'est mis à jour que 2 fois par seconde : modifier un texte à chaque frame coûte cher.
            onFpsText?.Invoke(fpsPrefix + Mathf.RoundToInt(currentFps).ToString());
            onEntitiesText?.Invoke(entitiesPrefix + EntityRegistry.ActiveCount.ToString());
        }
    }
}
