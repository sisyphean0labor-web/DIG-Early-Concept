using UnityEngine;

public class GameManager : MonoBehaviour
{
    //для сохранений 
    public int[] localScorn;

    [Header("Player")]
    public int[] money;
    public float speed;

    [Header("Player Weapon")]
    public int[] damage;
    public int gunNum, gunStage;

    [Header("Player Storage")]
    public int[] maxStorage;
    public int strNum, strStage;

    [Header("Player Scales")]
    public int moneyScale;
    public int damageScale;


    [Header("Cost")]
    public int[] cost_UpgradeSpeed;
    public int[] cost_UpgradeWeapon;
    public int[] cost_UpgradeStorage; 
    public int[] cost_UpgradeMoneyScale;
    public int[] cost_UpgradeDamageScale;



    void Awake()
    {
        LoadGame();
    }



    public event System.Action OnMoneyChanged;
    public void NotifyMoneyChanged()
    {
        OnMoneyChanged?.Invoke();
    }

    // ==========================================
    // СОХРАНЕНИЕ И ЗАГРУЗКА
    // ==========================================

    private const string KEY_MONEY = "save_money";
    private const string KEY_LOCAL_SCORN = "save_localScorn";
    private const string KEY_SPEED = "save_speed";
    private const string KEY_DAMAGE = "save_damage";
    private const string KEY_GUN_NUM = "save_gunNum";
    private const string KEY_GUN_STAGE = "save_gunStage";
    private const string KEY_MAX_STORAGE = "save_maxStorage";
    private const string KEY_STR_NUM = "save_strNum";
    private const string KEY_STR_STAGE = "save_strStage";
    private const string KEY_MONEY_SCALE = "save_moneyScale";
    private const string KEY_DAMAGE_SCALE = "save_damageScale";
    private const string KEY_COST_SPEED = "save_cost_UpgradeSpeed";
    private const string KEY_COST_WEAPON = "save_cost_UpgradeWeapon";
    private const string KEY_COST_STORAGE = "save_cost_UpgradeStorage";
    private const string KEY_COST_MONEY_SCALE = "save_cost_UpgradeMoneyScale";
    private const string KEY_COST_DAMAGE_SCALE = "save_cost_UpgradeDamageScale";
    private const string KEY_SAVED = "save_exists";

    public void SaveGame()
    {
        PlayerPrefs.SetString(KEY_MONEY, ArrayToString(money));
        PlayerPrefs.SetString(KEY_LOCAL_SCORN, ArrayToString(localScorn));
        PlayerPrefs.SetString(KEY_DAMAGE, ArrayToString(damage));
        PlayerPrefs.SetString(KEY_MAX_STORAGE, ArrayToString(maxStorage));
        PlayerPrefs.SetString(KEY_COST_SPEED, ArrayToString(cost_UpgradeSpeed));
        PlayerPrefs.SetString(KEY_COST_WEAPON, ArrayToString(cost_UpgradeWeapon));
        PlayerPrefs.SetString(KEY_COST_STORAGE, ArrayToString(cost_UpgradeStorage));
        PlayerPrefs.SetString(KEY_COST_MONEY_SCALE, ArrayToString(cost_UpgradeMoneyScale));
        PlayerPrefs.SetString(KEY_COST_DAMAGE_SCALE, ArrayToString(cost_UpgradeDamageScale));

        PlayerPrefs.SetFloat(KEY_SPEED, speed);
        
        PlayerPrefs.SetInt(KEY_GUN_NUM, gunNum);
        PlayerPrefs.SetInt(KEY_GUN_STAGE, gunStage);
        PlayerPrefs.SetInt(KEY_STR_NUM, strNum);
        PlayerPrefs.SetInt(KEY_STR_STAGE, strStage);
        PlayerPrefs.SetInt(KEY_MONEY_SCALE, moneyScale);
        PlayerPrefs.SetInt(KEY_DAMAGE_SCALE, damageScale);

        PlayerPrefs.SetInt(KEY_SAVED, 1);
        PlayerPrefs.Save(); // Принудительно сбрасываем на диск (важно для WebGL)
    }

    public bool HasSave()
    {
        return PlayerPrefs.GetInt(KEY_SAVED, 0) == 1;
    }

    public void LoadGame()
    {
        if (!HasSave()) return;

        money = StringToArray(PlayerPrefs.GetString(KEY_MONEY));
        localScorn = StringToArray(PlayerPrefs.GetString(KEY_LOCAL_SCORN));
        damage = StringToArray(PlayerPrefs.GetString(KEY_DAMAGE));
        maxStorage = StringToArray(PlayerPrefs.GetString(KEY_MAX_STORAGE));
        
        cost_UpgradeSpeed = StringToArray(PlayerPrefs.GetString(KEY_COST_SPEED));
        cost_UpgradeWeapon = StringToArray(PlayerPrefs.GetString(KEY_COST_WEAPON));
        cost_UpgradeStorage = StringToArray(PlayerPrefs.GetString(KEY_COST_STORAGE));
        cost_UpgradeMoneyScale = StringToArray(PlayerPrefs.GetString(KEY_COST_MONEY_SCALE));
        cost_UpgradeDamageScale = StringToArray(PlayerPrefs.GetString(KEY_COST_DAMAGE_SCALE));

        speed = PlayerPrefs.GetFloat(KEY_SPEED);
        
        gunNum = PlayerPrefs.GetInt(KEY_GUN_NUM);
        gunStage = PlayerPrefs.GetInt(KEY_GUN_STAGE);
        strNum = PlayerPrefs.GetInt(KEY_STR_NUM);
        strStage = PlayerPrefs.GetInt(KEY_STR_STAGE);
        moneyScale = PlayerPrefs.GetInt(KEY_MONEY_SCALE);
        damageScale = PlayerPrefs.GetInt(KEY_DAMAGE_SCALE);

        // Обновляем UI и подсветку, если нужно
        NotifyMoneyChanged();
    }

    // ==========================================
    // ПОЛНОЕ УДАЛЕНИЕ ДАННЫХ (СБРОС)
    // ==========================================
    
    public void DeleteSave()
    {
        PlayerPrefs.DeleteAll();
    }

    // ==========================================
    // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ДЛЯ МАССИВОВ
    // ==========================================

    // Сохраняем массив как строку через запятую: "10,20,30"
    private string ArrayToString(int[] array)
    {
        if (array == null || array.Length == 0) return "";
        return string.Join(",", array);
    }

    // Читаем строку и превращаем обратно в массив
    private int[] StringToArray(string str)
    {
        if (string.IsNullOrEmpty(str)) return new int[0];
        string[] parts = str.Split(',');
        int[] result = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i], out result[i]))
                result[i] = 0;
        }
        return result;
    }
}
