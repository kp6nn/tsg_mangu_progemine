using UnityEngine;

public class MethodsScript : MonoBehaviour
{
    void Start()
    {
        // Meetodi kutsume välja, kui kirjutame selle nime 
        SayHello();
        Attack();
        Jump();
        Reload();

        // Meetod aitab kokku hoida koodi kordusi. Selle asemel, et iga kord kirjutada koodi 
        // Debug.Log("Tere, Robert");  Debug.Log("Tere, Maria");  Debug.Log("Tere, Anna");
        Greet("Robert");
        Greet("Maria");
        Greet("Anna");

        // Numbrite liitmise meetod. Võtab sisse kaks argumenti(muutujat nimetatakse argumendiks, kui see läheb meetodisse)
        AddNumbers(5, 10);
        AddNumbers(20, 30);

        float squareSideOne = 5;
        float squareResult = CalculateSquareArea(squareSideOne);
        Debug.Log("Square with side: " + squareSideOne + ", Area is:" + squareResult);

        float squareSideTwo = 8;
        float squareResultTwo = CalculateSquareArea(squareSideTwo);
        Debug.Log("Square with side: " + squareSideTwo + ", Area is:" + squareResultTwo);



        float triangleSideOne = 6;
        float triangleHeightOne = 4;
        float triangleAreaOne = CalculateTriangleArea(triangleSideOne, triangleHeightOne);
        Debug.Log("Triangle with side: " + triangleSideOne + ", height: " + triangleHeightOne + ", Area is:" + triangleAreaOne);


        float triangleSideTwo = 3;
        float triangleHeightTwo = 8;
        float triangleAreaTwo = CalculateTriangleArea(triangleSideTwo, triangleHeightTwo); ;
        Debug.Log("Triangle with side: " + triangleSideTwo + ", height: " + triangleHeightTwo + ", Area is:" + triangleAreaTwo);
    }

    // Uus meetod, mis teretab mängijat
    // Meetodi nimi peab kirjeldama, mida meetod teeb
    void SayHello()
    {
        Debug.Log("Tere tulemast mängu!");
    }


    // Veel meetodeid.
    void Attack()
    {
        Debug.Log("Mängija ründab!");
    }

    void Jump()
    {
        Debug.Log("Mängija hüppab!");
    }

    void Reload()
    {
        Debug.Log("Mängija laeb relva!");
    }



    // Meetodid saavad sisse võtta muutuja ning seda enda sees kasutada.
    void Greet(string playerName)
    {
        Debug.Log("Tere, " + playerName);
    }

    void AddNumbers(int a, int b)
    {
        int result = a + b; // Esimesel korral, kui see meetod välja kututakse real 20, on a väärtus 5 ja b väärtus 10
                            // Teisel korra, kui seeetod välja kutsutakse real 21 on a väärtus 20 ja b väärtus 30
        Debug.Log(result);
    }

    float CalculateSquareArea(float side)
    {
        float area = side * side;
        return area;
    }

    float CalculateTriangleArea(float baseLength, float height)
    {
        float area = baseLength * height / 2;
        return area;
    }


}
