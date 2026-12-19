using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Ebac.Core.Singleton;

public class ItemManager : Singleton<ItemManager> {

    public SOInt coins;
    public TextMeshProUGUI uiTextCoins;

    private void Start() {
        Reset();
    }

    private void Reset() {
        
        coins.value = 0;
        UpdateUI();
    }

    public void AddCoins(int amount = 1) {

        coins.value += amount;
        UpdateUI();
    }

    private void UpdateUI() {
       // uiTextCoins.text = coins.ToString();
       //UIInGameManager.UpdateTextCoins(coins.Value.ToString());
    }

}
