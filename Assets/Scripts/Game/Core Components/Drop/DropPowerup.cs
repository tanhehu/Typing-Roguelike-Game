using System;
using Unity.VisualScripting;
using UnityEngine;

public class DropPowerup : MonoBehaviour
{
    public int dropChance;
    public bool drop;
    public IDropPowerup holder;

    private void OnDisable()
    {
        holder.dropTrigger -= Drop;
    }

    public void Start()
    {
        holder.dropTrigger += Drop;
        dropChance = UnityEngine.Random.Range(0, 101);
    }

    public void Drop(DropChance chance)
    {
        if (dropChance > (int)chance)
            return;

        PowerupController powerup = PowerupListController.Instance.SpawnPowerup();                                // Spawn powerup
        if (powerup != null)  powerup.transform.position = this.transform.position;                               // Set powerup position to enemy death position
    }
}

public enum DropChance
{
    Ork = 30,
    BloodMonster = 25,
    Demon = 40,
    LootBox = 70
}