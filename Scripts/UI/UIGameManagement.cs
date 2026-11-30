using TMPro;
using UnityEngine;

public class UIGameManagement : MonoBehaviour
{
    public TextMeshProUGUI ValueFps;
    public TextMeshProUGUI ValueWave;
    public TextMeshProUGUI ValueScore;
    public TextMeshProUGUI ValueEnemy;
    public TextMeshProUGUI PlayerNameTxt;

    private void OnEnable()
    {
        ValueWave.text = "VAGUE : " + 1.ToString();
        ValueEnemy.text = "ENEMY : " + 0.ToString();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.unscaledDeltaTime > 0f)
        {
            int fps = (int)(1.0f / Time.unscaledDeltaTime);
            ValueFps.text = "FPS : " + fps.ToString();
        }
        if (MyCharacter.mylistChar[0].Name == PlayerNameTxt.text)
        {
            MyCharacter.mylistChar[0].Score += 10;
        } else if (MyCharacter.mylistChar[1].Name == PlayerNameTxt.text)
        {
            MyCharacter.mylistChar[1].Score += 10;
        }
    }
}
