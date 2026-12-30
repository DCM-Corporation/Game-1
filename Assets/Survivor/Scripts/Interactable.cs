using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    [TextArea(2, 4)]
    public string[] messages = new string[]
    {
        "Hola, sobreviviente. Todo está en silencio por aquí...",
        "Encontraste una nota arrugada en el suelo.",
        "«No salgas después del anochecer. La puerta principal está cerrada.»"
    };

    public DialogueManager dialogueManager;
    public GameObject interactPrompt;

    private bool playerNearby = false;

    void Start()
    {
        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (dialogueManager == null || Keyboard.current == null) return;

        if (interactPrompt != null)
        {
            interactPrompt.SetActive(playerNearby && !dialogueManager.IsDialogueOpen);
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (dialogueManager.IsDialogueOpen)
            {
                dialogueManager.NextLine();
            }
            else if (playerNearby)
            {
                dialogueManager.StartDialogue(messages);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Survivor")
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Survivor")
        {
            playerNearby = false;
        }
    }
}