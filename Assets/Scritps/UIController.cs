using UnityEngine;
using UnityEngine.UIElements;
using DG.Tweening;

public class UIController : MonoBehaviour
{
    private VisualElement _bottomContainer;
    private VisualElement _scrim;
    private VisualElement _bottomSheet;
    private Button _openButton;
    private Button _closeButton;
    
    private VisualElement _boy;
    private VisualElement _girl;

    private Label _message;
    
    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _bottomContainer = root.Q("Container-Bottom");
        _openButton = root.Q<Button>("Button_Open");
        _closeButton = root.Q<Button>("Button_Close");
        _scrim = root.Q("Scrim");
        _bottomSheet = root.Q<VisualElement>("BottomSheet");
        
        _boy = root.Q<VisualElement>("Image_Boy");
        _girl = root.Q<VisualElement>("Image_Girl");
        
        _message = root.Q<Label>("Message");

        _bottomContainer.style.display = DisplayStyle.None;
        
        
        _openButton.RegisterCallback<ClickEvent>(OnOpenButtonClicked);
        _closeButton.RegisterCallback<ClickEvent>(OnCloseButtonClicked);

        
        // To start after the first frame
        Invoke("AnimateBoy", 0.1f);
        
        _bottomSheet.RegisterCallback<TransitionEndEvent>(OnBottomSheetDown);
    }

    private void OnOpenButtonClicked(ClickEvent e)
    {
        _bottomContainer.style.display = DisplayStyle.Flex;
        
        _bottomSheet.AddToClassList("bottomsheet--up");
        _scrim.AddToClassList("scrim--fadein");

        Invoke("AnimateGirl", 1f);
    }
    
    private void OnCloseButtonClicked(ClickEvent e)
    {
        _bottomContainer.style.display = DisplayStyle.None;
        
        _bottomSheet.RemoveFromClassList("bottomsheet--up");
        _scrim.RemoveFromClassList("scrim--fadein");
    }

    private void AnimateGirl()
    {
        _girl.ToggleInClassList("image--girl--up");
        _girl.RegisterCallback<TransitionEndEvent>(
            evt => _girl.ToggleInClassList("image--girl--up")
        );
        
        _message.text = string.Empty;
        string m = "Sed in rebus apertissimis nimium longi sumus";
        DOTween.To(()=> _message.text, x => _message.text = x, m, 3f).SetEase(Ease.Linear);

    }


    private void OnBottomSheetDown(TransitionEndEvent evn)
    {
        if (!_bottomSheet.ClassListContains("bottomsheet--up"))
        {
            _bottomContainer.style.display = DisplayStyle.None;
            _message.text = string.Empty;
        }
    }
    
    private void AnimateBoy()
    {
        _boy.RemoveFromClassList("image--boy--inair");
    }

    private void Update()
    {
        
    }

}
