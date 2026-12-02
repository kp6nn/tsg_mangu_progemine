using System;
using UnityEngine;

public class VariablesScript : MonoBehaviour
{
    private void Start()
    {
        // 1) Muutujate loomine ja nendele esmase väärtuse andmine
        int age = 30;                         // 'int' täisarvud
        float height = 1.70f;                 // 'float' komakohaga numbrid
        string name = "Erik";                 // 'string' tekst
        bool isStudent = true;                // 'bool' true/false väärtus. Tõene või väärt. Rohkem väärtusi sellel olla ei saa.

        // Kirjutame logidesse Name: Erik
        Debug.Log("Name: " + name);

        // Järgmised kaks rida annavad sama tulemuse.
        Debug.Log("Name: " + name + ", Age: " + age + ", Height: " + height + ", IsStudent: " + isStudent);
        Debug.Log($"Name: {name}, Age: {age}, Height: {height}, IsStudent: {isStudent}");

        // 2) Muutuja väärtuse ülekirjutamine
        age = 31; 
        height = height + 1.00f;            // height = height + 1.00f tähendab, et height = 1.70 + 1.00f, kuna eelnevalt oli height väärtus 1.7. Tulemuseks on 2.7
        name = "Jaanus";
        isStudent = false;


        // Logime muutujad uuesti välja, kui nüüd on neil uued väärtused
        Debug.Log($"After changes → Age: {age}, Height: {height}, IsStudent: {isStudent}\n");

        // 3) Saame luua ka muutuja mille väärtus ei saa üle kirjutada, kui kirjutame muutuja tüüp ette sõna const
        const float pi = 3.14159f;
        Debug.Log($"Pi is a constant: {pi}");

        // 5) Näideted liitmise võimalustest liitmisest
        int score = 95;
        score += 5;                           // lisame 5
        age++;                                // lisame 1
        Debug.Log($"After += and ++ → Score: {score}, Age: {age}\n");

        // 6) Stringi kasutamise näited
        string greeting = "Hello, " + name + "!";
        string info = $"{greeting} You are now {age} years old and your score is {score}.";
        Debug.Log(info + "\n");


        // 8) Näide, et me saame anda ühele muutujale väärtuse kasutades teist tüüpi muutuja, kui me teeme tüübi konversiooni
        float d = 7.8f;
        int truncated = (int)d;               // käsitleb d muutujat kui int tüüpi ainult sellel real. Kõik mis on peale koma kaob ära.
        int rounded = (int)Math.Round(d);     // Konverteerimine koos ümardamisega.
        Debug.Log($"d: {d}, truncated: {truncated}, rounded: {rounded}");

        // 9) Muutujale uue väärtuse andmine. 
        int x = 5;
        int y = x;    // y saab algväärtuse 5
        y = 99;       // muudab y väärtuse 99 peale, aga x jääb siiski 5
        Debug.Log($"Value types → x: {x}, y: {y} (x unchanged)");

    }
}
