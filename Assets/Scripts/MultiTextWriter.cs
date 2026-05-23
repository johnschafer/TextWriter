using UnityEngine;
using TMPro;
using System.Linq;

public class MultiTextWriter : MonoBehaviour
{
    private TextMeshProUGUI[] messageTxt;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private float timePerCharacter = .1f;
    [SerializeField]
    private bool invisibleCharacters = true;

    private void Awake()
    {
        messageTxt = this.GetComponentsInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        for(int i = 0; i < messageTxt.Count(); i++)
        {
            StartAudioSource();
            TextWriter.AddWriter_Static(messageTxt[i], messageTxt[i].text, timePerCharacter, invisibleCharacters, StopAudioSource, true);
        }
    }

    private void StartAudioSource()
    {
        audioSource.Play();
    }
    private void StopAudioSource()
    {
        audioSource.Stop();
    }
}
