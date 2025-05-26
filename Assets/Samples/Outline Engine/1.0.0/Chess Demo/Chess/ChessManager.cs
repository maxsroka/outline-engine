using UnityEngine;
using UnityEngine.UIElements;

namespace SHADERGEAR.OutlineEngine.Samples.Chess
{
    public class ChessManager : MonoBehaviour
    {
        [SerializeField] GameObject[] pieces;
        [SerializeField] UIDocument document;
        [SerializeField] OutlineEngine outlineEngine;

        int selected = 0;

        void Start()
        {
            Select(0);

            var root = document.rootVisualElement;
            root.Q<Slider>("width-slider").RegisterValueChangedCallback(OnWidthSliderValueChanged);
            root.Q<Slider>("softness-slider").RegisterValueChangedCallback(OnSoftnessSliderValueChanged);
            root.Q<Button>("piece-left-btn").clicked += OnPieceButtonLeftClicked;
            root.Q<Button>("piece-right-btn").clicked += OnPieceButtonRightClicked;
            root.Q<Button>("randomize-btn").clicked += OnRandomizeButtonClicked;
            root.Q<Slider>("hue-slider").RegisterValueChangedCallback(OnColorSliderChanged);
            root.Q<Slider>("saturation-slider").RegisterValueChangedCallback(OnColorSliderChanged);
            root.Q<Slider>("value-slider").RegisterValueChangedCallback(OnColorSliderChanged);
            root.Q<Slider>("alpha-slider").RegisterValueChangedCallback(OnColorSliderChanged);

            var h = root.Q<Slider>("hue-slider").value;
            var s = root.Q<Slider>("saturation-slider").value;
            var v = root.Q<Slider>("value-slider").value;
            var a = root.Q<Slider>("alpha-slider").value;
            var width = (int)root.Q<Slider>("width-slider").value;
            var softness = root.Q<Slider>("softness-slider").value;

            var color = Color.HSVToRGB(h, s, v);
            outlineEngine.Outline.Color = color;
            outlineEngine.Outline.Width = width;
            outlineEngine.Outline.Softness = softness;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                Select(selected + 1);
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow)  || Input.GetKeyDown(KeyCode.A))
            {
                Select(selected - 1);
            }
        }

        public void Select(int index)
        {
            pieces[selected].SetActive(false);

            selected = index;
            if (selected >= pieces.Length)
            {
                selected = 0;
            }
            else if (selected < 0)
            {
                selected = pieces.Length - 1;
            }
            
            pieces[selected].SetActive(true);

            document.rootVisualElement.Q<Label>("piece-name").text = pieces[selected].name;
        }

        void OnWidthSliderValueChanged(ChangeEvent<float> changeEvent)
        {
            outlineEngine.Outline.Width = (int)changeEvent.newValue;
            outlineEngine.Refresh();
        }

        void OnSoftnessSliderValueChanged(ChangeEvent<float> changeEvent)
        {
            outlineEngine.Outline.Softness = changeEvent.newValue;
            outlineEngine.Refresh();
        }

        void OnPieceButtonLeftClicked()
        {
            Select(selected - 1);
        }
        
        void OnPieceButtonRightClicked()
        {
            Select(selected + 1);
        }

        void OnRandomizeButtonClicked()
        {
            outlineEngine.Outline.Width = Random.Range(0, 5) == 1 ? 1 : Random.Range(1, 257);
            outlineEngine.Outline.Softness = Random.Range(0, 3) == 1 ? 0.05f : Random.Range(0f, 0.5f);

            var color = Random.ColorHSV();
            color.a = Random.Range(0, 3) == 1 ? 1f : Random.Range(0.5f, 1f);
            outlineEngine.Outline.Color = color;
            outlineEngine.Refresh();

            Select(Random.Range(0, pieces.Length));

            Color.RGBToHSV(color, out var h, out var s, out var v);
            var root = document.rootVisualElement;
            root.Q<Slider>("hue-slider").value = h;
            root.Q<Slider>("saturation-slider").value = s;
            root.Q<Slider>("value-slider").value = v;
            root.Q<Slider>("alpha-slider").value = color.a;
            root.Q<Slider>("width-slider").value = outlineEngine.Outline.Width;
            root.Q<Slider>("softness-slider").value = outlineEngine.Outline.Softness;
        }

        void OnColorSliderChanged(ChangeEvent<float> changeEvent)
        {
            var root = document.rootVisualElement;
            var hue = root.Q<Slider>("hue-slider").value;
            var saturation = root.Q<Slider>("saturation-slider").value;
            var value = root.Q<Slider>("value-slider").value;
            var alpha = root.Q<Slider>("alpha-slider").value;

            var color = Color.HSVToRGB(hue, saturation, value);
            color.a = alpha;

            outlineEngine.Outline.Color = color;
            outlineEngine.Refresh();
        }
    }
}