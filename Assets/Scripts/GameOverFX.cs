using UnityEngine;
using UnityEngine.UI;

public class GameOverFX : MonoBehaviour
{
    [SerializeField] private RectTransform titleGroup;
    [SerializeField] private Text mainTitleText;
    [SerializeField] private Text glowTitleText;
    [SerializeField] private RectTransform cardTransform;

    private float animTimer = 0f;
    private readonly Color colorA = new Color(1f, 0.20f, 0.30f, 1f);
    private readonly Color colorB = new Color(1f, 0.62f, 0.14f, 1f);

    public void Configure(RectTransform titleGrp, Text mainTxt, Text glowTxt, RectTransform card)
    {
        titleGroup = titleGrp;
        mainTitleText = mainTxt;
        glowTitleText = glowTxt;
        cardTransform = card;
    }

    private void OnEnable()
    {
        animTimer = 0f;
        if (cardTransform != null)
        {
            cardTransform.localScale = new Vector3(0.7f, 0.7f, 1f);
        }
        if (titleGroup != null)
        {
            titleGroup.localScale = new Vector3(0.3f, 0.3f, 1f);
            titleGroup.localRotation = Quaternion.Euler(0f, 0f, -6f);
        }
    }

    private void Update()
    {
        animTimer += Time.unscaledDeltaTime;

        // Entrada elastica de la tarjeta
        if (cardTransform != null)
        {
            float cardT = Mathf.Clamp01(animTimer / 0.28f);
            float eased = 1f - Mathf.Pow(1f - cardT, 3f);
            float s = Mathf.Lerp(0.75f, 1f, eased);
            cardTransform.localScale = new Vector3(s, s, 1f);
        }

        // Entrada con rebote + pulso arcade para el letrero GAME OVER
        if (titleGroup != null)
        {
            if (animTimer < 0.38f)
            {
                float t = animTimer / 0.38f;
                float overshoot = Mathf.Sin(t * Mathf.PI * 0.85f) * 1.18f;
                float scale = t < 0.65f
                    ? Mathf.Lerp(0.3f, 1.15f, t / 0.65f)
                    : Mathf.Lerp(1.15f, 1f, (t - 0.65f) / 0.35f);
                scale = Mathf.Max(scale, overshoot * 0.85f);
                titleGroup.localScale = new Vector3(scale, scale, 1f);
                float angle = Mathf.Lerp(-6f, 0f, Mathf.Clamp01(t * 1.3f));
                titleGroup.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
            else
            {
                float pulse = 1f + Mathf.Sin((animTimer - 0.38f) * 4.2f) * 0.045f;
                float tilt = Mathf.Sin((animTimer - 0.38f) * 2.1f) * 1.5f;
                titleGroup.localScale = new Vector3(pulse, pulse, 1f);
                titleGroup.localRotation = Quaternion.Euler(0f, 0f, tilt);
            }
        }

        // Brillo cambiante estilo neon rojo/naranja
        float colorMix = (Mathf.Sin(animTimer * 5f) + 1f) * 0.5f;
        if (mainTitleText != null)
        {
            mainTitleText.color = Color.Lerp(colorA, colorB, colorMix * 0.65f);
        }
        if (glowTitleText != null)
        {
            Color g = Color.Lerp(colorA, colorB, 1f - colorMix);
            g.a = 0.38f + Mathf.Sin(animTimer * 6f) * 0.14f;
            glowTitleText.color = g;
        }
    }
}
