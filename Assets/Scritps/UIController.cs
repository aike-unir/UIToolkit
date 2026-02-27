using UnityEngine;
using UnityEngine.UIElements;
using DG.Tweening;

public class UIController : MonoBehaviour
{
    private const string BootomContainer = "Container-Bottom";
    private const string Scrim = "Scrim";
    
    private const string ButtonOpen = "Button_Open";
    private const string ButtonClose = "Button_Close";
    private const string BottomSheet = "BottomSheet";
    private const string Message = "Message";
    private const string ImageBoy = "Image_Boy";
    private const string ImageGirl = "Image_Girl";
    
    private VisualElement _bottomContainer;
    private VisualElement _scrim;
    private VisualElement _bottomSheet;
    private Button _openButton;
    private Button _closeButton;
    private VisualElement _boy;
    private VisualElement _girl;
    private Label _message;
    
    // Start is called before the first frame update
    void Awake()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _bottomContainer = root.Q(BootomContainer);
        _openButton = root.Q<Button>(ButtonOpen);
        _closeButton = root.Q<Button>(ButtonClose);
        _scrim = root.Q<VisualElement>(Scrim);
        _bottomSheet = root.Q<VisualElement>(BottomSheet);
        _boy = root.Q<VisualElement>(ImageBoy);
        _girl = root.Q<VisualElement>(ImageGirl);
        _message = root.Q<Label>(Message);

        
        _bottomContainer.style.display = DisplayStyle.None;

        // To start after the first frame
        Invoke("AnimateBoy", 0.1f);
    }


    private void OnEnable()
    {
        _openButton.RegisterCallback<ClickEvent>(OnOpenButtonClicked);
        _closeButton.RegisterCallback<ClickEvent>(OnCloseButtonClicked);
        _bottomSheet.RegisterCallback<TransitionEndEvent>(OnBottomSheetDown);
    }

    private void OnDisable()
    {
        _openButton.UnregisterCallback<ClickEvent>(OnOpenButtonClicked);
        _closeButton.UnregisterCallback<ClickEvent>(OnCloseButtonClicked);
        _bottomSheet.UnregisterCallback<TransitionEndEvent>(OnBottomSheetDown);
    }

    #region Events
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
    
    private void OnBottomSheetDown(TransitionEndEvent evn)
    {
        if (!_bottomSheet.ClassListContains("bottomsheet--up"))
        {
            _bottomContainer.style.display = DisplayStyle.None;
            _message.text = string.Empty;
        }
    }
    #endregion
    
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

    private void AnimateBoy()
    {
        _boy.RemoveFromClassList("image--boy--inair");
    }


}
