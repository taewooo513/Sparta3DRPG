using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoUIManager
{
    public RectTransform hpBar;
    public TextMeshProUGUI goldText;
    public GameObject gameClearUI;

    public void UpdateGoldText(int gold)
    {
        goldText.text = gold.ToString();
    }

    public void UpdateHpBar(float maxHp, float curHp)
    {
        float width = 1f / maxHp * curHp;
        hpBar.transform.localScale = new Vector3(width <= 0 ? 0 : width, 1);
    }

    public void OnClickTitleButton()
    {
        SceneManager.LoadScene("TitleScene");
    }

    public void ActiveGameClearUI()
    {
        gameClearUI.SetActive(true);
    }
}
