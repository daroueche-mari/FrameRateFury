using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Joystick virtuel flottant : il apparaît là où le pouce touche la moitié basse de l'écran.
// Fonctionne au doigt sur téléphone et à la souris dans l'éditeur (écran tactile en priorité, sinon souris).
// Les visuels (fond + poignée) sont optionnels : ce sont des Images dans un Canvas en Screen Space - Overlay.
public class VirtualJoystick : MonoBehaviour
{
    [Header("Réglages")]
    [SerializeField] private float radiusInInches = 0.5f;            // course du stick, en pouces réels
    [SerializeField] [Range(0f, 0.9f)] private float deadZone = 0.15f;
    [SerializeField] [Range(0.1f, 1f)] private float activeAreaHeight = 0.5f;   // zone tactile (part de l'écran depuis le bas)

    [Header("Visuels (optionnels)")]
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;

    [Header("Au repos (quand personne ne touche l'écran)")]
    [SerializeField] private bool showWhenIdle = true;                        // montre le joystick pour que le joueur sache où toucher
    [SerializeField] private Vector2 idleScreenPosition = new Vector2(0.5f, 0.22f);   // position en part de l'écran (0,0 = bas gauche ; 1,1 = haut droite)

    private bool isActive;
    private Vector2 origin;
    private Vector2 direction;

    // Direction entre (-1, -1) et (1, 1), longueur entre 0 et 1.
    public Vector2 Direction
    {
        get { return direction; }
    }

    public bool IsActive
    {
        get { return isActive; }
    }

    private void OnEnable()
    {
        Stop();
    }

    // Le jeu s'arrête (retour au menu) : on cache le joystick, sinon il resterait affiché sur les menus.
    private void OnDisable()
    {
        ShowVisuals(false);
    }

    private void Start()
    {
        Stop();
    }

    private void Update()
    {
        bool isPressed = false;
        bool justPressed = false;
        Vector2 pointerPosition = Vector2.zero;

        // Sur téléphone : on lit directement le premier doigt posé sur l'écran.
        Touchscreen touchscreen = Touchscreen.current;
        bool touchUsed = false;

        if (touchscreen != null)
        {
            if (touchscreen.primaryTouch.press.isPressed || touchscreen.primaryTouch.press.wasReleasedThisFrame)
            {
                isPressed = touchscreen.primaryTouch.press.isPressed;
                justPressed = touchscreen.primaryTouch.press.wasPressedThisFrame;
                pointerPosition = touchscreen.primaryTouch.position.ReadValue();
                touchUsed = true;
            }
        }

        // Dans l'éditeur (ou si personne ne touche l'écran) : la souris.
        Mouse mouse = Mouse.current;

        if (!touchUsed && mouse != null)
        {
            isPressed = mouse.leftButton.isPressed;
            justPressed = mouse.leftButton.wasPressedThisFrame;
            pointerPosition = mouse.position.ReadValue();
        }

        if (!isActive)
        {
            bool inActiveArea = pointerPosition.y <= Screen.height * activeAreaHeight;

            if (justPressed && inActiveArea && !IsPointerOverUI())
            {
                isActive = true;
                origin = pointerPosition;
                ShowVisuals(true);
            }
        }

        if (isActive)
        {
            if (!isPressed)
            {
                Stop();
                return;
            }

            UpdateDirection(pointerPosition);
        }
    }

    // Vrai si le doigt (ou la souris) est sur un élément d'UI, comme le bouton pause :
    // dans ce cas, le joystick ne s'active pas et laisse le bouton recevoir le clic.
    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        return EventSystem.current.IsPointerOverGameObject();
    }

    private void UpdateDirection(Vector2 pointerPosition)
    {
        float dpi = Screen.dpi;

        if (dpi <= 0f)
        {
            dpi = 160f;   // certains appareils ne donnent pas leur dpi
        }

        float radiusInPixels = radiusInInches * dpi;
        Vector2 offset = Vector2.ClampMagnitude(pointerPosition - origin, radiusInPixels);
        Vector2 input = offset / radiusInPixels;
        float strength = input.magnitude;

        if (strength < deadZone)
        {
            direction = Vector2.zero;
        }
        else
        {
            // On remet la force entre 0 et 1 après la zone morte, pour un démarrage en douceur.
            float scaledStrength = (strength - deadZone) / (1f - deadZone);
            direction = input.normalized * scaledStrength;
        }

        if (background != null)
        {
            background.position = origin;
        }

        if (handle != null)
        {
            handle.position = origin + offset;
        }
    }

    private void Stop()
    {
        isActive = false;
        direction = Vector2.zero;

        if (showWhenIdle)
        {
            // Au repos, le joystick reste affiché à sa place de départ, poignée au centre.
            Vector2 idlePosition = new Vector2(Screen.width * idleScreenPosition.x, Screen.height * idleScreenPosition.y);

            if (background != null)
            {
                background.position = idlePosition;
            }

            if (handle != null)
            {
                handle.position = idlePosition;
            }

            ShowVisuals(true);
        }
        else
        {
            ShowVisuals(false);
        }
    }

    private void ShowVisuals(bool visible)
    {
        if (background != null)
        {
            background.gameObject.SetActive(visible);
        }

        if (handle != null)
        {
            handle.gameObject.SetActive(visible);
        }
    }
}