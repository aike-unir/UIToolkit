using UnityEngine;
using UnityEngine.UIElements;

public class UIController : MonoBehaviour
{
    private VisualElement _bottomContainer;
    private VisualElement _scrim;
    private VisualElement _bottomSheet;
    private Button _openButton;
    private Button _closeButton;
    
    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _bottomContainer = root.Q("Container-Bottom");
        _openButton = root.Q<Button>("Button_Open");
        _closeButton = root.Q<Button>("Button_Close");
        _scrim = root.Q("Scrim");
        _bottomSheet = root.Q<VisualElement>("BottomSheet");

        _bottomContainer.style.display = DisplayStyle.None;
        
        
        _openButton.RegisterCallback<ClickEvent>(OnOpenButtonClicked);
        _closeButton.RegisterCallback<ClickEvent>(OnCloseButtonClicked);
    }

    private void OnOpenButtonClicked(ClickEvent e)
    {
        _bottomContainer.style.display = DisplayStyle.Flex;
        
        _bottomSheet.AddToClassList("bottomsheet--up");
        _scrim.AddToClassList("scrim--fadein");
    }
    
    private void OnCloseButtonClicked(ClickEvent e)
    {
        _bottomContainer.style.display = DisplayStyle.None;
        
        _bottomSheet.RemoveFromClassList("bottomsheet--up");
        _scrim.RemoveFromClassList("scrim--fadein");
    }

}
