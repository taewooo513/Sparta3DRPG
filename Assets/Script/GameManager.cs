using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public void GameClear()
    {
        Time.timeScale = 0;
        UIManager.Instance.FindUIManager<GameUIManager>(UIKey.GAMEUIMANAGERKEY).ActiveGameClearUI();
    }
}
