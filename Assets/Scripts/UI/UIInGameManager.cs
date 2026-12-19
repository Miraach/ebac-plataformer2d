using UnityEngine;
using TMPro;
using Ebac.Core.Singleton;

public class UIInGameManager : Singleton<UIInGameManager>
{

    public TextMeshProUGUI uiTextCoins;

    public static void UpdateTextCoins(string s) {

        Instance.uiTextCoins.text = s;
    }

}
