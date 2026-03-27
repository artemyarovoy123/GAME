using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using TMPro;

[ExecuteAlways]
public class UIButton : MonoBehaviour,
    IPointerClickHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Behavior")]
    public bool applyOnlyInPlayMode = true;

    [Header("Text Settings")]
    public string text;
    public float fontSize = 36;
    public TMP_FontAsset font;
    public Color textColor = Color.white;

    [Header("Button Image")]
    public Sprite sprite;
    public Color imageColor = Color.white;

    [Header("Events")]
    public UnityEvent onLeftClick;
    public UnityEvent onRightClick;
    public UnityEvent onHold;

    [Header("Hold Settings")]
    public float holdTime = 0.5f;

    private TMP_Text tmpText;
    private Image image;

    private bool isHolding = false;
    private float holdTimer = 0f;
    private bool holdTriggered = false;

    void OnValidate()
    {
        if (applyOnlyInPlayMode && !Application.isPlaying)
            return;

        Apply();
    }

    void Awake()
    {
        if (applyOnlyInPlayMode && !Application.isPlaying)
            return;

        Apply();
    }

    void Start()
    {
        Apply();
    }

    void Update()
    {
        if (!isHolding) return;

        holdTimer += Time.deltaTime;

        if (!holdTriggered && holdTimer >= holdTime)
        {
            holdTriggered = true;
            onHold?.Invoke();
        }
    }

    public void Apply()
    {
        if (tmpText == null)
            tmpText = GetComponentInChildren<TMP_Text>();

        if (image == null)
            image = GetComponent<Image>();

        if (tmpText != null)
        {
            tmpText.text = text;
            tmpText.fontSize = fontSize;

            if (font != null)
                tmpText.font = font;

            tmpText.color = textColor;
        }

        if (image != null)
        {
            if (sprite != null)
                image.sprite = sprite;

            image.color = imageColor;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            onLeftClick?.Invoke();

        if (eventData.button == PointerEventData.InputButton.Right)
            onRightClick?.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        isHolding = true;
        holdTimer = 0f;
        holdTriggered = false;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }
}