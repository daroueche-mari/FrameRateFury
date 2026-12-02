using TMPro;
using UnityEngine;
using System.Threading.Tasks;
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
    
    public async void ShowScoreUI()
    {
        if (MyCharacter.mylistChar[0].Name == PlayerNameTxt.text)
        {
            MyCharacter.mylistChar[0].StatScore++;
            ValueScore.text = "SCORE : " + MyCharacter.mylistChar[0].StatScore.ToString();
            await Task.Delay(1800);
        }
        else if (MyCharacter.mylistChar[1].Name == PlayerNameTxt.text)
        {
            MyCharacter.mylistChar[1].StatScore++;
            ValueScore.text = "SCORE : " + MyCharacter.mylistChar[1].StatScore.ToString();
            await Task.Delay(1800);
        }
    }
}
