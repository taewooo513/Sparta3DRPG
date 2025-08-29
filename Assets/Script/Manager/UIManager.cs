using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UIKey // define 찾아도없더라고여
{
    public const string GAMEUIMANAGERKEY = "GameUI";
    public const string TITLEUIMANAGERKEY = "TitleUI";
    public const string INVENTORYMANAGERKEY = "InventoryUI";
    //public const string GAMEMANAGER = "";
}
public class UIManager : Singleton<UIManager>
{
    public Dictionary<string, MonoUIManager> uiManagers;

    private void Awake()
    {
        uiManagers = new Dictionary<string, MonoUIManager>();
    }
    public void ResetUIManages()
    {
        uiManagers.Clear();
    }

    public bool InsertUIManager(string key, MonoUIManager monoUIManager)
    {
        if (uiManagers.TryGetValue(key, out MonoUIManager val))
        {
            Debug.LogError("UIManager: {key} is already exists.");
            return false;
        }
        uiManagers.Add(key, monoUIManager);
        return true;
    }

    public T FindUIManager<T>(string key) where T : MonoUIManager // 사용할때 형변환 하기 귀찮아서 제네릭으로 만들었습니다
    {
        if (uiManagers.TryGetValue(key, out MonoUIManager val))
        {
            return (T)val;
        }
        Debug.LogError($"UIManager: {key} is Not Find.");
        return null;
    }
    public MonoUIManager FindUIManager(string key)
    {
        if (uiManagers.TryGetValue(key, out MonoUIManager val)) // 형변환 필요없는 공용 함수는 코드가 너무길어져서 이거로
        {
            return val;
        }
        Debug.LogError($"UIManager: {key} is Not Find.");
        return null;
    }
    public bool SetActiveUIManager(string key, bool isActive)
    {
        if (uiManagers.TryGetValue(key, out MonoUIManager val))
        {
            val.gameObject.SetActive(isActive);
            return true;
        }
        Debug.LogError($"UIManager: {key} is Not Find ");
        return false;
    }
}
