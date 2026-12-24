using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Only handles how the tooltip looks. MagnifyingGlass decides what is shown and when.
public class MagnifyingGlassUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Canvas canvas;
    [Tooltip("Empty RectTransform that gets moved on top of the lens")]
    [SerializeField] private RectTransform root;
    [SerializeField] private RectTransform iconRow;
    [SerializeField] private TextMeshProUGUI pageText;
    [SerializeField] private Image iconPrefab;
    [Tooltip("Arrow between icons")]
    [SerializeField] private GameObject arrowPrefab;
    [Tooltip("Mouse icon. A child of Root, NOT of the icon row")]
    [SerializeField] private RectTransform mouseHint;
 
    [Header("Page Icons")]
    [SerializeField] private Sprite infoIcon;
    [SerializeField] private Sprite loreIcon;
 
    [Header("Look")]
    [SerializeField] private Material selectedMaterial;
    [SerializeField] private Material idleMaterial;
    [Tooltip("Used instead of the two above for tarot card icons")]
    [SerializeField] private Material cardSelectedMaterial;
    [SerializeField] private Material cardIdleMaterial;
    [Tooltip("Nudges the mouse from the bottom right corner of the next icon, in canvas units")]
    [SerializeField] private Vector2 mouseHintOffset = Vector2.zero;

    [Header("Text Placement")]
    [Tooltip("Canvas units from the lens centre to the text edge")]
    [SerializeField] private float textSideOffset = 160f;
    [Tooltip("Fraction (0-1) of the screen width kept free at each edge")]
    [SerializeField] private float screenMargin = 0.03f;
    
    private readonly List<TooltipPage> _pages = new List<TooltipPage>();
    private readonly List<Image> _icons = new List<Image>();
    private int _pageIndex;
    private bool _textOnLeft;
 
    public Sprite InfoIcon => infoIcon;
    public Sprite LoreIcon => loreIcon;
 
    public void Show(List<TooltipPage> pages)
    {
        Hide();
        if (pages.Count == 0) return;
 
        _pages.AddRange(pages); // our own copy
        root.gameObject.SetActive(true);
        BuildIcons();
        // Position the icons now, so the mouse knows where to go on the first frame
        LayoutRebuilder.ForceRebuildLayoutImmediate(iconRow);
        ShowPage(0);
    }
 
    public void Hide()
    {
        _pages.Clear();
        _icons.Clear();
        _pageIndex = 0;
 
        foreach (Transform child in iconRow)
        {
            // Destroy happens at the end of the frame, so disable first
            // to stop the layout group from counting the old icons
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
 
        root.gameObject.SetActive(false);
    }
 
    // Returns false if there was nothing to switch to
    public bool NextPage()
    {
        if (_pages.Count < 2) return false;
 
        // % wraps the index back to 0 after the last page
        ShowPage((_pageIndex + 1) % _pages.Count);
        return true;
    }
 
    private void BuildIcons()
    {
        for (int i = 0; i < _pages.Count; i++)
        {
            if (i > 0)
                Instantiate(arrowPrefab, iconRow);

            Image icon = Instantiate(iconPrefab, iconRow);
            icon.sprite = _pages[i].Icon;
            icon.preserveAspect = true; // fit inside the square without stretching
            _icons.Add(icon);
        }

        mouseHint.gameObject.SetActive(_pages.Count > 1);
    }

    private void ShowPage(int index)
    {
        _pageIndex = index;
        pageText.text = _pages[index].Text;
        pageText.ForceMeshUpdate(); // so textBounds is correct this same frame
 
        for (int i = 0; i < _icons.Count; i++)
        {
            bool selected = i == index;

            if (_pages[i].IsCard)
                _icons[i].material = selected ? cardSelectedMaterial : cardIdleMaterial;
            else
                _icons[i].material = selected ? selectedMaterial : idleMaterial;
        }

        PlaceMouseHint();
    }

    private void PlaceMouseHint()
    {
        if (_icons.Count < 2) return;

        // The icon the next right-click will take you to (% loops back to the first)
        Image next = _icons[(_pageIndex + 1) % _icons.Count];
        Rect box = next.rectTransform.rect;

        // preserveAspect shrinks the picture inside its box, so work out the size
        // actually drawn. Otherwise the mouse floats away from narrow icons like cards
        Vector2 spriteSize = next.sprite != null ? next.sprite.rect.size : box.size;
        float scale = Mathf.Min(box.width / spriteSize.x, box.height / spriteSize.y);
        Vector2 drawn = spriteSize * scale;

        Vector2 corner = box.center + new Vector2(0, drawn.y) * 0.5f;
        mouseHint.position = next.rectTransform.TransformPoint(corner + mouseHintOffset);
    }

    // Moves the whole tooltip on top of a point in the 3D world
    public void Follow(Vector3 worldPoint, Camera cam)
    {
        if (_pages.Count == 0) return;
 
        // 3D world -> screen pixels -> a position on the canvas
        Vector2 screen = cam.WorldToScreenPoint(worldPoint);
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)canvas.transform, screen, canvas.worldCamera, out Vector3 canvasPoint))
        {
            root.position = canvasPoint;
        }
 
        PlaceText(screen.x, cam.pixelWidth);
        PlaceMouseHint();
    }
 
    private void PlaceText(float lensX, float screenWidth)
    {
        // Canvas units * scaleFactor = screen pixels
        float reach = (textSideOffset + pageText.textBounds.size.x) * canvas.scaleFactor;
        float margin = screenWidth * screenMargin;
 
        bool fitsRight = lensX + reach <= screenWidth - margin;
        bool fitsLeft = lensX - reach >= margin;
 
        // Stay on the current side until it stops fitting, which prevents flickering
        if (_textOnLeft && !fitsLeft && fitsRight) _textOnLeft = false;
        else if (!_textOnLeft && !fitsRight && fitsLeft) _textOnLeft = true;
 
        RectTransform rect = pageText.rectTransform;
        rect.pivot = new Vector2(_textOnLeft ? 1f : 0f, rect.pivot.y);
        rect.anchoredPosition = new Vector2(_textOnLeft ? -textSideOffset : textSideOffset,
            rect.anchoredPosition.y);
        pageText.horizontalAlignment = _textOnLeft
            ? HorizontalAlignmentOptions.Right
            : HorizontalAlignmentOptions.Left;
    }
}