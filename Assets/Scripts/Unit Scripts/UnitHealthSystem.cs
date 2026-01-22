using PurrNet;
using UnityEngine;
using TMPro;
using System.Globalization;
using System;

public class UnitHealthSystem : HealthSystem
{
    public ResourceBar healthBar;
    public GameObject healthBarContainer;

    public event Action<UnitHealthSystem> OnDeath;

    [SerializeField] SyncVar<int> unitMaxHealth = new(100);
    public int UnitMaxHealth
    {
        get { return unitMaxHealth.value; }
        set { unitMaxHealth.value = Mathf.Max(0, value); }
    }

    [SerializeField] SyncVar<int> unitCurrentHealth;
    public int UnitCurrentHealth
    {
        get { return unitCurrentHealth.value; }
        set { unitCurrentHealth.value = Mathf.Max(0, value); }
    }

    [SerializeField] int unitArmor = 2;
    public int UnitArmor
    {
        get { return unitArmor; }
        set { unitArmor = value; }
    }

    [SerializeField] int unitMagicResist = 2;
    public int UnitMagicResist
    {
        get { return unitMagicResist; }
        set { unitMagicResist = value; }
    }

    private void Awake()
    {
        unitCurrentHealth = new(unitMaxHealth);
        unitCurrentHealth.onChanged += OnHealthChanged;
    }

    new private void OnDestroy()
    {
        unitCurrentHealth.onChanged -= OnHealthChanged;
        OnDeath = null;
    }

    protected override void OnSpawned()
    {
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        healthBar.SetMaxValue(UnitMaxHealth);
        healthBar.SetCurrentValue(UnitCurrentHealth);
    }

    private void OnHealthChanged(int newValue)
    {
        UpdateHealthBar();
        if (UnitCurrentHealth < UnitMaxHealth)
        {
            ToggleHealthBar(true);
        }
        else
        {
            ToggleHealthBar(false);
        }

        if (UnitCurrentHealth <= 0)
        {
            UnitDeath();
        }
    }

    [ServerRpc]
    public override void TakeDamage(int damage, AttackType attackType, GameObject source)
    {
        if (attackType == AttackType.Physical)
        {
            UnitCurrentHealth -= (damage - unitArmor);
        }
        else if (attackType == AttackType.Magic)
        {
            UnitCurrentHealth -= (damage - unitMagicResist);
        }

        if (GetComponent<UnitAttackSystem>() && (GetComponent<UnitAttackSystem>().targetToAttack == null))
        {
            if (source != null && isSpawned)
                GetComponent<UnitAttackSystem>().SyncTarget(source);
        }
    }


    public virtual void UnitDeath()
    {
        OnDeath?.Invoke(this);
        Destroy(gameObject);
    }

    public void ToggleHealthBar(bool isVisible)
    {
        if (healthBar && healthBarContainer)
        {
            healthBarContainer.SetActive(isVisible);
        }
    }
}
