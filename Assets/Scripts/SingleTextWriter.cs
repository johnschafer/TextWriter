using System;
using TMPro;
using UnityEngine;

public class SingleTextWriter : MonoBehaviour
{
    private string messageTxt;
    private TextMeshProUGUI messageBox;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private float timePerCharacter = .1f;
    [SerializeField]
    private bool invisibleCharacters = true;

    private void Awake()
    {
        messageBox = this.GetComponent<TextMeshProUGUI>();
        messageTxt = messageBox.text;
    }

    void Start()
    {
        StartAudioSource();
        TextWriter.AddWriter_Static(messageBox, messageTxt, timePerCharacter, invisibleCharacters, StopAudioSource, true);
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
