using UnityEngine;
using UnityEngine.UIElements;

public class CustomSlider : MonoBehaviour
{
    //  Root Visual Element
    private VisualElement m_Root;
    
    // Slider
    private VisualElement m_Slider;
    
    // Dragger
    private VisualElement m_Dragger;
    
    // New Dragger
    private VisualElement m_NewDragger;
    
    // Bar
    private VisualElement m_Bar;

    private void Start()
    {
        m_Root = GetComponent<UIDocument>().rootVisualElement;
        m_Slider = m_Root.Q<VisualElement>("MySlider");
        m_Dragger = m_Root.Q<VisualElement>("unity-dragger");
        
        // Add bar to the dragger
        AddElements();

        // Cuando el valor del slider cambia
        m_Slider.RegisterCallback<ChangeEvent<float>>(SliderValueChanged);
        
        // cuando el layout del slider es calculado
        m_Slider.RegisterCallback<GeometryChangedEvent>(SliderInit);
        
    }

    private void SliderValueChanged(ChangeEvent<float> evt)
    {
        Vector2 dist = new Vector2((m_NewDragger.layout.width - m_Dragger.layout.width) / 2, (m_NewDragger.layout.height - m_Dragger.layout.height) / 2);
        Vector2 pos = m_Dragger.worldTransform.GetPosition();
        m_NewDragger.style.translate = m_NewDragger.parent.WorldToLocal(pos - dist);
    }

    private void SliderInit(GeometryChangedEvent evt)
    {
        Vector2 dist = new Vector2((m_NewDragger.layout.width - m_Dragger.layout.width) / 2, (m_NewDragger.layout.height - m_Dragger.layout.height) / 2);
        Vector2 pos = m_Dragger.worldTransform.GetPosition();
        m_NewDragger.style.translate = m_NewDragger.parent.WorldToLocal(pos - dist);
    }
    
    void AddElements()
    {
        m_Bar = new VisualElement();
        m_Dragger.Add(m_Bar);
        
        m_Bar.AddToClassList("bar");

        m_NewDragger = new VisualElement();
        m_Slider.Add(m_NewDragger);
        m_NewDragger.name = "NewDragger";
        m_NewDragger.AddToClassList("newDragger");
        m_NewDragger.pickingMode = PickingMode.Ignore;

        /*
        m_Bar.name = "Bar";
        IStyle style = m_Bar.style;
        style.width = 100f;
        style.height = 100f;
        style.backgroundColor = Color.red;
        */
    }
}
