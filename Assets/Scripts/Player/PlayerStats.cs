using UnityEngine;

public class PlayerStats : UnitStats, ISavedData
{
    [SerializeField] private GameObject bodyObj;
    [SerializeField] private GameObject gunSlotObj;
    private void OnEnable()
    {
        StartListenMessages();
    }

    private void OnDisable()
    {
        StopListenMessages();
    }

    private void OnDestroy()
    {
        StopListenMessages();
    }

    private void ShowHidePlayer(bool isShow)
    {
        bodyObj.SetActive(!isShow);
        gunSlotObj.SetActive(!isShow);
    }

    public override void Hit(float damage)
    {
        base.Hit(damage);
        if (currentHP <= 0)
        {
            Messanger.onPlayerIsDead?.Invoke();
            Destroy(gameObject);
        }
    }

    public void SaveData()
    {
        DataSaver.Instance.playerStats.playerHP = currentHP;
    }

    public void LoadData()
    {
        currentHP = DataSaver.Instance.playerStats.playerHP;
        currentHP = currentHP == 0 ? maxHP : currentHP;
    }

    private void StartListenMessages()
    {
        Messanger.onPlayerInInventory += ShowHidePlayer;
        Messanger.onNeedLoadData += LoadData;
        Messanger.onNeedSavedData += SaveData;
    }

    private void StopListenMessages() 
    {
        Messanger.onPlayerInInventory -= ShowHidePlayer;
        Messanger.onNeedLoadData -= LoadData;
        Messanger.onNeedSavedData -= SaveData;
    }
}
