using UnityEngine;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip startClip;
        [SerializeField] AudioClip clickClip;
        [SerializeField] AudioClip slideClip;

        void Start()
        {
            source.PlayOneShot(startClip);
        }

        public void PlayClick()
        {
            source.PlayOneShot(clickClip);
        }

        public void PlaySlide()
        {
            if (!source.isPlaying)
            {
                source.PlayOneShot(slideClip, 0.5f);
            }
        }
    }
}