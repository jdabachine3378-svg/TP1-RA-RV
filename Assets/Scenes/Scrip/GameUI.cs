using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;

    public TMP_Text messageText;

    void Awake()
    {
        Instance = this;
        messageText.text = "";
    }

    public void ShowMessage(string text)
    {
        messageText.text = text;
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), 2f); 
    }

    void ClearMessage()
    {
        messageText.text = "";
    }
}
