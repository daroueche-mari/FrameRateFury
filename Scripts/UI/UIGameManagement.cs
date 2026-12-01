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
        int retreatone = MyCharacter.mylistChar[0].Score - MyCharacter.mylistChar[0].Score;
    int retreattwo = MyCharacter.mylistChar[1].Score - MyCharacter.mylistChar[1].Score;
    }
  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
        ShowFpsUI();
        ShowScoreUI();
    }

    public void ShowFpsUI()
    {
        if (Time.unscaledDeltaTime > 0f)
        {
            int fps = (int)(1.0f / Time.unscaledDeltaTime);
            ValueFps.text = "FPS : " + fps.ToString();
        }
    }
    
    public void ShowScoreUI()
    {
        if (MyCharacter.mylistChar[0].Name == PlayerNameTxt.text)
        {
            MyCharacter.mylistChar[0].Score += 1;
            ValueScore.text = "SCORE : " + MyCharacter.mylistChar[0].Score.ToString();
        }
        else if (MyCharacter.mylistChar[1].Name == PlayerNameTxt.text)
        {
          
            MyCharacter.mylistChar[1].Score += 1;
            ValueScore.text = "SCORE : " + MyCharacter.mylistChar[1].Score.ToString();
        } 
    }
}
