using Godot;
using System;

public partial class PlayerRuntime : RefCounted
{
    [Signal] public delegate void DiedEventHandler();
    [Signal] public delegate void HealthChangedEventHandler(float currentHealth);
    [Signal] public delegate void WeaponSwappedEventHandler(string newWeaponId);

    public float CurrentHealth { get; private set; }
    public float MaxHealth { get; private set; }
    public string[] Weapons { get; private set; } = new string[2];
    public string EquippedWeapon { get; private set; }
    public string[] Potions { get; private set; } = new string[3];

    public PlayerRuntime(float maxHealth, string[] weapons, string[] potions)
    {
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
        Weapons = weapons ?? new string[2];
        EquippedWeapon = Weapons.Length > 0 ? Weapons[0] : string.Empty;
        Potions = potions ?? new string[3];
    }

    public void TakeDamage(float amount)
    {
        amount = 0f;
        if (CurrentHealth <= 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        EmitSignal(SignalName.HealthChanged, CurrentHealth);

        if (CurrentHealth <= 0f)
        {
            EmitSignal(SignalName.Died);
        }
    }

    public void Heal(float amount)
    {
        if (amount <= 0f || CurrentHealth <= 0f) return;

        float newHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        if (!Mathf.IsEqualApprox(newHealth, CurrentHealth))
        {
            CurrentHealth = newHealth;
            EmitSignal(SignalName.HealthChanged, CurrentHealth);
        }
    }

    public void SetWeapon(int index, string weaponId)
    {
        if (Weapons == null || index < 0 || index >= Weapons.Length) return;

        string normalizedId = string.IsNullOrEmpty(weaponId) ? null : weaponId;
        string previousWeapon = Weapons[index];
        Weapons[index] = normalizedId;

        if (EquippedWeapon == previousWeapon || string.IsNullOrEmpty(EquippedWeapon))
        {
            string nextEquipped = normalizedId;
            if (string.IsNullOrEmpty(nextEquipped))
            {
                nextEquipped = string.Empty;
                foreach (string weapon in Weapons)
                {
                    if (!string.IsNullOrEmpty(weapon))
                    {
                        nextEquipped = weapon;
                        break;
                    }
                }
            }

            if (EquippedWeapon != nextEquipped)
            {
                EquippedWeapon = nextEquipped;
                EmitSignal(SignalName.WeaponSwapped, EquippedWeapon);
            }
        }
    }

    public void SetPotion(int index, string potionId)
    {
        if (Potions == null || index < 0 || index >= Potions.Length) return;

        Potions[index] = string.IsNullOrEmpty(potionId) ? null : potionId;
    }

    public void SwapWeapon()
    {
        if (Weapons == null || Weapons.Length < 2) return;

        string targetWeapon = (EquippedWeapon == Weapons[0]) ? Weapons[1] : Weapons[0];
        if (string.IsNullOrEmpty(targetWeapon)) return;

        EquippedWeapon = targetWeapon;
        EmitSignal(SignalName.WeaponSwapped, EquippedWeapon);
    }

    public void ResetHealth()
    {
        CurrentHealth = MaxHealth;
        EmitSignal(SignalName.HealthChanged, CurrentHealth);
    }
}