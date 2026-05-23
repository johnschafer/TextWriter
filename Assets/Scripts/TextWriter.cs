using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System;
using UnityEngine.InputSystem;
using System.Text;
using System.Text.RegularExpressions;

public class TextWriter : MonoBehaviour
{

    private static TextWriter instance;

    private List<TextWriterSingle> textWriterSingleList;

    private void Awake()
    {
        instance = this;
        textWriterSingleList = new List<TextWriterSingle> ();
    }
    /// <summary>
    /// Adds a text writer to display each character based on time.
    /// </summary>
    /// <param name="uiText">TM Pro Text Message component.</param>
    /// <param name="textToWrite">The text to write.</param>
    /// <param name="timePerCharacter">Time per character in seconds.</param>
    /// <param name="invisibleCharacters">Prepopulates the text, false to have characters move.</param>
    /// <param name="removeWriterBeforeAdd">Default to true, prevents duplication.</param>
    /// <param name="onComplete">Action for on complete to text writer.</param>
    /// <returns></returns>
    public static TextWriterSingle AddWriter_Static(TextMeshProUGUI uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters, Action onComplete, bool removeWriterBeforeAdd = true)
    {
        if(instance == null)
        {
            Debug.LogError("[TextWriter] No TextWriter instance found in scene.");
            return null;
        }

        if (removeWriterBeforeAdd)
        {
            instance.RemoveWriter(uiText);
        }
        return instance.AddWriter(uiText, textToWrite, timePerCharacter, invisibleCharacters, onComplete);
    }

    private TextWriterSingle AddWriter(TextMeshProUGUI uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters, Action onComplete)
    {
        if(uiText == null)
        {
            Debug.LogError("[TextWriter] uiText is null. Cannot add writer.");
            return null;
        }

        TextWriterSingle textWriterSingle = new TextWriterSingle(uiText, textToWrite, timePerCharacter, invisibleCharacters, onComplete);
        textWriterSingleList.Add(textWriterSingle);
        return textWriterSingle;
    }

    public static void RemoveWriter_Static(TextMeshProUGUI uiText)
    {
        if (instance == null)
        {
            Debug.LogError("[TextWriter] No TextWriter instance found in scene.");
            return;
        }
        instance.RemoveWriter(uiText);
    }

    private void RemoveWriter(TextMeshProUGUI uiText)
    {
        for(int i = 0; i < textWriterSingleList.Count; i++)
        {
            if (textWriterSingleList[i].GetUIText() == uiText)
            {
                textWriterSingleList.RemoveAt(i);
                i--;
            }
        }
    }

    private void Update()
    {
        bool mousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        // Check for skip input
        if((mousePressed || spacePressed) && textWriterSingleList.Count > 0)
        {
            textWriterSingleList[0].WriteAllAndDestroy();
            return;
        }

        for(int i = 0; i < textWriterSingleList.Count; i++)
        {
            bool destroyInstance = textWriterSingleList[i].Update();
            if (destroyInstance)
            {
                textWriterSingleList.RemoveAt(i);
                i--;
            }
        }
    }
}

/// <summary>
/// Represents a single TextWriter instance.
/// </summary>
public class TextWriterSingle
{
    private TextMeshProUGUI uiText;
    private string textToWrite;
    private int characterIndex;
    private float timePerCharacter;
    private float timer;
    private bool invisibleCharacters;
    private Action onComplete;

    public TextWriterSingle(TextMeshProUGUI uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters, Action onComplete)
    {
        this.uiText = uiText;
        this.textToWrite = textToWrite;
        this.timePerCharacter = Mathf.Max(0.001f, timePerCharacter);
        this.invisibleCharacters = invisibleCharacters;
        this.onComplete = onComplete;
        characterIndex = 0;
    }

    // Returns true on complete.
    public bool Update()
    {
        timer -= Time.deltaTime;
        while (timer <= 0f)
        {
            // Display next character
            timer += timePerCharacter;
            characterIndex = SkipRichTextTags(textToWrite, characterIndex);
            characterIndex++;

            string visibleText = textToWrite.Substring(0, characterIndex);
            string hiddenText = textToWrite.Substring(characterIndex);

            if (invisibleCharacters)
            {
                //Close any open tags before hiding the rest to prevent bleed
                string closingTags = GetClosingTags(visibleText);
                uiText.text = visibleText + closingTags + "<color=#00000000>" + StripRichTextTags(hiddenText) + "</color>";
            }
            uiText.text = visibleText;

            if (characterIndex >= textToWrite.Length)
            {
                if(onComplete != null) onComplete();
                return true;
            }
        }

        return false;
    }

    public TextMeshProUGUI GetUIText()
    {
        return uiText;
    }

    public bool IsActive()
    {
        return characterIndex < textToWrite.Length;
    }

    public void WriteAllAndDestroy()
    {
        uiText.text = textToWrite;
        characterIndex = textToWrite.Length;
        if (onComplete != null) onComplete();
        TextWriter.RemoveWriter_Static(uiText);
    }

    private int SkipRichTextTags(string text, int index)
    {
        if(index < text.Length && text[index] == '<')
        {
            int closeIndex = text.IndexOf('>', index);
            if(closeIndex != -1)
            {
                return closeIndex;
            }
        }
        return index;
    }

    private string StripRichTextTags(string text)
    {
        StringBuilder result = new StringBuilder();
        bool insideTag = false;
        foreach (char c in text)
        {
            if(c == '<') insideTag = true;
            else if (c == '>') insideTag = false;
            else if (!insideTag) result.Append(c);
        }
        return result.ToString();
    }

    private string GetClosingTags(string text)
    {
        // Tracks opened tags and return the closing tags needed.
        StringBuilder closingTags = new StringBuilder();
        MatchCollection matches = Regex.Matches(text, @"<(\w+)[^>]*>");

        foreach (Match match in matches)
        {
            string tag = match.Groups[1].Value;
            // Check it isn't already closed
            if(!Regex.IsMatch(text, $@"</{tag}>"))
            {
                closingTags.Insert(0, $"</{tag}>");
            }
        }
        return closingTags.ToString();
    }
}
