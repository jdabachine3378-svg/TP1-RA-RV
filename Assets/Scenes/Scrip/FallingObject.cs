using UnityEngine;

public class FallingObject : MonoBehaviour
{
    private bool hasFallen = false;

    void Update()
    {
        // y < 0)
        if (!hasFallen && transform.position.y < 0f)
        {
            hasFallen = true;
            GameUI.Instance.ShowMessage("سقط الجسم!");
        }
    }
}