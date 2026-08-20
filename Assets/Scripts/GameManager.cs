using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update

    private PlayerInput playerInput;
    void Start()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
