using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleUIManager : MonoUIManager
{
    public GameObject titleUI;
    public GameObject stageUI;
    public GameObject equipmentUI;

    public void OnClickStartButton()
    {
        titleUI.SetActive(false);
        stageUI.SetActive(true);
    }
    public void OnClickEquipmentButton()
    {
        titleUI.SetActive(false);
        equipmentUI.SetActive(true);
    }

    public void OnClickBackButton()
    {
        titleUI.SetActive(true);
        stageUI.SetActive(false);
        equipmentUI.SetActive(false);
    }

    public void OnClickStageButton(int index)
    {
        PlayerManager.Instance.stage = index;
        SceneManager.LoadScene("MainGame");
    }
}
