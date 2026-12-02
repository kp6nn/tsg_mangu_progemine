using UnityEngine;

public class IfConditionsScript : MonoBehaviour
{

    int items = 8;
    int inventorySize = 10;

    int mana = 50;

    private void Start()
    {
        bool isTired = false;

        energyChecker(isTired);
        isTired = true;
        energyChecker(isTired);

        int temperature = 0;
        weatherCheckker(temperature);
        temperature = 5;
        weatherCheckker(temperature);
        temperature = 15;
        weatherCheckker(temperature);
        temperature = 25;
        weatherCheckker(temperature);
        temperature = -20;
        weatherCheckker(temperature);


        CheckNumber(7);
        CheckNumber(10);


        int health = 80;
        health = Heal(health, 30);

        Debug.Log(health);


        Attack("Sword");
        Attack("Bow");
        Attack("Staff");

        CollectItem();
        CollectItem();
        CollectItem();

        OpenDoor(false, true);
        OpenDoor(false, false);
        OpenDoor(true, false);


    }


    private void energyChecker(bool isTired)
    {
        if (isTired)
        {
            Debug.Log("I am tired");
        }
        else
        {
            Debug.Log("I am not tired");
        }
    }

    // ÜLESANNE: Palun muuta seda meetodit selliselt, et kui sisend on alla 0, siis öelda, et "it is freezing outside"
    private void weatherCheckker(int temperature)
    {
        if (temperature == 0)
        {
            Debug.Log("It is chilly outside");
        }
        else if (temperature < 10)
        {
            Debug.Log("It is chilly outside");
        }
        else if (temperature < 20)
        {
            Debug.Log("It is quite warm outside");
        }
        else
        {
            Debug.Log("It is hot outside");
        }
    }


    void CheckNumber(int number)
    {
        if (number % 2 == 0) // Jäägi kontroll, kui jääk on 0, on tegu paari arvuga, kui on 1, on tegu paaritu arvuga.
        {
            Debug.Log("Paarisarv");
        }
        else
        {
            Debug.Log("Paaritu arv");
        }
    }

    int Heal(int health, int healing)
    {
        health += healing;

        if (health > 100)
        {
            health = 100;
        }

        return health;
    }

    void Attack(string weapon)
    {
        if (weapon == "Sword")
        {
            Debug.Log("Swing!");
        }
        else if (weapon == "Bow")
        {
            Debug.Log("Shoot!");
        }
        else if (weapon == "Staff")
        {
            Debug.Log("Cast spell!");
        }
        else
        {
            Debug.Log("Unknown weapon!");
        }
    }

    void CollectItem()
    {
        if (items >= inventorySize)
        {
            Debug.Log("Inventory is full!");
        }
        else
        {
            items++;
            Debug.Log("Item collected!");
        }
    }

    void CastSpell(int manaCost, bool spellReady)
    {
        if (mana >= manaCost && spellReady) // Ja tingimus, mana peab olema üle mana cost ja spell ready peab olema True
        {
            mana -= manaCost;
            Debug.Log("Spell cast!");
        }
        else 
        {
            Debug.Log("Not enough mana or spell is not ready");
        }
    }

    void OpenDoor(bool hasKey, bool knowsPassword)
    {
        if (hasKey || knowsPassword) //  Või tingimus, üks kahest peab olema True väärtusega
        {
            Debug.Log("Door opened!");
        }
        else
        {
            Debug.Log("Access denied!");
        }
    }
}
