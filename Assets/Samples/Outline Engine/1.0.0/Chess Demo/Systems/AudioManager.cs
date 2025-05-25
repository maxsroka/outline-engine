using UnityEngine;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip startClip;
        [SerializeField] AudioClip clickClip;

        void Start()
        {
            source.PlayOneShot(startClip);
        }
    }
}