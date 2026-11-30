using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PreGameManagement : MonoBehaviour
{
    public GameObject FilterBlack;
    public GameObject PreGamePanel;
    public GameObject GamePanel;
    public GameObject PreGameManager;
    public GameObject GManager;
    public GameObject UIGManager;
    public GameObject MyPlayer;
    public GameObject myJoy;
    public TextMeshProUGUI PlayerNameInG;
    public TextMeshProUGUI PlayerScoreInG;

    void OnEnable()
    {
        FilterBlack.SetActive(true);
    }

    public void CheckCharacter(int indicator)
    {
        int retreatone = MyCharacter.mylistChar[0].Score - MyCharacter.mylistChar[0].Score;
        int retreattwo = MyCharacter.mylistChar[1].Score - MyCharacter.mylistChar[1].Score;

        if (indicator == 0)
        {
            PlayerNameInG.text = MyCharacter.mylistChar[0].Name;
            PlayerScoreInG.text = "SCORE : " + retreatone.ToString();
        } else if (indicator == 1)
        {
            PlayerNameInG.text = MyCharacter.mylistChar[1].Name;
            PlayerScoreInG.text = "SCORE : " + retreattwo.ToString();
        }
    }

    public void ReadyToStartGame()
    {
        if (PreGamePanel.activeInHierarchy && !GamePanel.activeInHierarchy)
        {
            FilterBlack.SetActive(false);
            PreGamePanel.SetActive(false);
            PreGameManager.SetActive(false);
            GManager.SetActive(true);
            UIGManager.SetActive(true);
            GamePanel.SetActive(true);
            MyPlayer.SetActive(true);
            myJoy.SetActive(true);
        }
    }
}