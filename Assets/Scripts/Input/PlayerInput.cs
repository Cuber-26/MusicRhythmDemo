using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private Queue<InputEvent> inputQueue = new Queue<InputEvent>();
    private KeyCode[] inputKeys =
    {
        KeyCode.E,
        KeyCode.F,
        KeyCode.H,
        KeyCode.I
    };
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckInput();
    }

    private void CheckInput()
    {
        for (int i = 0; i < inputKeys.Length; i++)
        {
            if (Input.GetKeyDown(inputKeys[i]))
            {
                InputEvent inputEvent = new InputEvent
                {
                    InputType = (InputType)i,
                    timestamp = Time.time
                };

                inputQueue.Enqueue(inputEvent);
                //Debug.Log($"[PlayerInput] Input: {inputEvent.InputType}, Time: {inputEvent.timestamp}");
            }
        }
    }

    public bool HasInput()
    {
        return inputQueue.Count > 0;
    }

    public InputEvent GetNextInput()
    {
        return inputQueue.Dequeue();
    }
}
