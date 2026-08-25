using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private Queue<InputEvent> inputQueue = new Queue<InputEvent>();   // 输入队列

    private KeyCode[] inputKeys =          // 玩家输入按键，默认键位EFHI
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
        CheckInput();                       // 更新输入情况
    }

    private void CheckInput()               // 检查是否有输入
    {
        for (int i = 0; i < inputKeys.Length; i++)   // 四个键位逐个检查
        {
            if (Input.GetKeyDown(inputKeys[i]))      // 如果按下按键则在队列中添加输入信息
            {

                double timestamp = AudioSettings.dspTime;

                InputEvent inputEvent = new InputEvent
                {
                    InputType = (InputType)i,
                    timestamp = AudioSettings.dspTime
                };

                inputQueue.Enqueue(inputEvent);
                //Debug.Log($"[PlayerInput] Input: {inputEvent.InputType}, Time: {inputEvent.timestamp}");
            }
        }
    }

    public bool HasInput()            // 判断当前是否还存在输入
    {
        return inputQueue.Count > 0;
    }

    public InputEvent GetNextInput()  // 获取输入队列队首
    {
        return inputQueue.Dequeue();
    }
}
