using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Dialogue : MonoBehaviour
{
    [SerializeField] Canvas canvas;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] float activationDistance = 3.5f;
    [SerializeField] List<string> lines;

    [SerializeField] UnityEvent onStartDialogue;
    [SerializeField] UnityEvent onEndDialogue;

    private bool isShowing;
    private bool needsResetting;
    private int lineIndex;
    private GameObject player;
    private InputAction interactAction;

    private void Awake()
    {
        if (lines.Count == 0)
        {
            enabled = false;
        }

        canvas.gameObject.SetActive(false);

        player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Could not find GameObject with Player tag");
        }

        interactAction = InputSystem.actions.FindAction("Interact");

    }

    private void Update()
    {
        if (Vector3.Distance(player.transform.position, transform.position) < activationDistance)
        {
            if (!isShowing && !needsResetting)
            {
                BeginDialogue();
            }
        }
        else
        {
            needsResetting = false;
            if (isShowing)
            {
                EndDialogue();
            }
        }

        if (isShowing)
        {
            if (interactAction.WasPressedThisFrame())
            {
                AdvanceDialogue();
            }
        }
    }

    private void OnInteract()
    {
        if (isShowing)
        {
            AdvanceDialogue();
        }
    }

    private void LateUpdate()
    {
        if (!isShowing)
            return;

        canvas.transform.LookAt(Camera.main.transform.position);
    }

    public void BeginDialogue()
    {
        isShowing = true;
        canvas.gameObject.SetActive(isShowing);
        text.text = lines[lineIndex];
        onStartDialogue.Invoke();
    }

    public void EndDialogue()
    {
        isShowing = false;
        canvas.gameObject.SetActive(isShowing);
        lineIndex = 0;
        onEndDialogue.Invoke();
    }

    public void AdvanceDialogue()
    {
        lineIndex++;
        if (lineIndex >= lines.Count)
        {
            EndDialogue();
            needsResetting = true;
        }

        text.text = lines[lineIndex];
    }
}
