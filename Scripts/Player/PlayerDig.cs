using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerDig : MonoBehaviour
{
    [Header("Usings")]
    [SerializeField] private GameManager gm;
    [SerializeField] private PlayerMove pm;
    [SerializeField] private Massives mas;
    [SerializeField] private Scorn scorn_script;

    [Header("Параметры")]
    [SerializeField] private int[] localStorage;
    [SerializeField] private float digCooldown = 0.2f;
    [SerializeField] private float _digTimer = 0f;

    [Header("UI")]
    [SerializeField] private Text storageTxt;
    [SerializeField] private Text moneyTxt;
    [SerializeField] private GameObject upgradePannel;

    [Header("Уязвимые точки")]
    [SerializeField]private Uyazvimost u_script;
    [SerializeField]private bool isU;

    [Header("Sound")]
    [SerializeField] private Sound_Player s_p;
    [SerializeField] private AudioClip copanie;
    [SerializeField] private AudioClip sell, upgrade;


    void Start()
    {
        TextingStorage();
        TextingMoney();
    }

    void Update()
    {
        _digTimer -= Time.deltaTime;

        if(gm.gunNum < 4)
        {
            if (Input.GetKeyDown(KeyCode.J) && pm.isOnScorn && _digTimer <= 0f)
            {
                if(isU)
                {
                    _DIG(gm.damageScale);
                    u_script.RandomizePosition();
                } 
                else _DIG();

                _digTimer = digCooldown;
            }
        }
        else
        {
            if(Input.GetKey(KeyCode.J) && pm.isOnScorn && _digTimer <= 0f)
            {
                if(isU)
                {
                    _DIG(gm.damageScale);
                    u_script.RandomizePosition();
                } 
                else _DIG();

                if(gm.gunNum >= 5) Sold(gm.moneyScale);

                _digTimer = digCooldown;
            }
        }
        

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            _CanselUpgrade();
        }
    }

    public void _DIG(int damageScale = 1)
    {
        if(scorn_script.percentScale <= 0.005f) return;

        // Сколько ещё влезет в хранилище
        int[] freeSpace = mas.Do_Minus(gm.maxStorage, localStorage);

        // Если места нет — выходим
        if (mas.Compare(freeSpace, new int[freeSpace.Length]) <= 0)
            return;

        // Сколько реально выкопаем: min(damage, freeSpace)
        int[] toDig;
        int[] damage = mas.MultiplyByInt(gm.damage, damageScale);
        if (mas.Compare(damage, freeSpace) <= 0)
            toDig = damage;
        else
            toDig = freeSpace;

        FreezeForSeconds(0.3f);
        // Копаем и добавляем в хранилище
        s_p.PlaySound(copanie);
        scorn_script.DIG(toDig);
        localStorage = mas.Plus(localStorage, toDig);

        TextingStorage();
    }
    private void TextingStorage()
    {
        storageTxt.text = mas.Texting(localStorage) + "/" + mas.Texting(gm.maxStorage) + "ед.";
    }


    public void Sold(int factor = 0)
    {
        gm.money = mas.Plus(gm.money, mas.MultiplyScaling(localStorage, factor));

        if (mas.IsNotZero(localStorage) && gm.gunNum <5) s_p.PlaySound(sell);
        localStorage = mas.Nulling(localStorage);

        TextingStorage();
        TextingMoney();

        gm.SaveGame();
    }
    private void TextingMoney()
    {
        moneyTxt.text = mas.Texting(gm.money, "#");
    }



    public void FreezeForSeconds(float seconds)
    {
        StartCoroutine(FreezeRoutine(seconds));
    }

    private IEnumerator FreezeRoutine(float seconds)
    {
        pm.isCanMove = false;
        yield return new WaitForSeconds(seconds);
        pm.isCanMove = true;
    }



    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sell"))
        {
            Sold(gm.moneyScale);
        }
        else if(other.CompareTag("Upgrade"))
        {
            upgradePannel.SetActive(true);
            s_p.PlaySound(upgrade);
        }
        else if(other.CompareTag("Damage"))
        {
            isU = true;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Damage"))
        {
            isU = false;
        }
    }


    public void _CanselUpgrade()
    {
        upgradePannel.SetActive(false);
    }



}
