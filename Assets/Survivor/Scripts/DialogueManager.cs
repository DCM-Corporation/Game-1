using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("Referencias de UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [Header("Configuración de Texto")]
    public float typingSpeed = 0.04f;

    [Header("Audio")]
    public AudioSource typingAudioSource;
    public AudioClip typingClip;
    [Range(0f, 1f)]
    public float typingVolume = 0.3f;

    private Queue<string> sentences = new Queue<string>();
    private Coroutine typingCoroutine;
    private bool isDialogueActive = false;

    public bool IsDialogueActive => isDialogueActive;
    public bool IsDialogueOpen => isDialogueActive;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (typingAudioSource == null)
            typingAudioSource = GetComponent<AudioSource>();
    }

    public void StartDialogue(string[] lines)
    {
        if (lines == null || lines.Length == 0) return;

        sentences.Clear();
        foreach (string line in lines)
        {
            sentences.Enqueue(line);
        }

        isDialogueActive = true;
        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeLine(sentence));
    }

    public void NextLine()
    {
        DisplayNextSentence();
    }

    private IEnumerator TypeLine(string line)
    {
        if (dialogueText != null)
            dialogueText.text = "";

        foreach (char c in line.ToCharArray())
        {
            if (dialogueText != null)
                dialogueText.text += c;

            if (typingAudioSource != null && typingClip != null && !char.IsWhiteSpace(c))
            {
                typingAudioSource.pitch = Random.Range(0.92f, 1.08f);
                typingAudioSource.PlayOneShot(typingClip, typingVolume);
            }

            yield return new WaitForSeconds(typingSpeed);
        }
    }

    public void EndDialogue()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isDialogueActive = false;
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}