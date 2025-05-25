using UnityEngine;
using UnityEngine.UIElements;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip startClip;
        [SerializeField] AudioClip clickClip;
        [SerializeField] AudioClip slideClip;
        [SerializeField] UIDocument document;

        void Start()
        {
            source.PlayOneShot(startClip);
            document.rootVisualElement.Query<Button>().ForEach(button =>
            {
                button.clicked += () =>
                {
                    source.PlayOneShot(clickClip);
                };
            });

            document.rootVisualElement.Query<Slider>().ForEach(button =>
            {
                button.RegisterValueChangedCallback(ev =>
                {
                    if (!source.isPlaying)
                    {
                        source.PlayOneShot(slideClip, 0.5f);
                    }
                });
            });
        }
    }
}