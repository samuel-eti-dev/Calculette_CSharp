using System;

public static class Calculette {
    public static void Calcul() {
        Console.Write("Entrez le premier nombre : ");
        string? entreeA = Console.ReadLine();

        if (!int.TryParse(entreeA, out int a)) {
            Console.WriteLine("Entrée invalide pour le premier nombre !");
            return;
        }

        Console.Write("Entrez un opérateur (+, -, *, /) : ");
        string? operateur = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(operateur)) {
            Console.WriteLine("Opérateur invalide !");
            return;
        }

        Console.Write("Entrez le deuxième nombre : ");
        string? entreeB = Console.ReadLine();

        if (!int.TryParse(entreeB, out int b)) {
            Console.WriteLine("Entrée invalide pour le deuxième nombre !");
            return;
        }

        double resultat = 0;

        switch (operateur) {
            case "+":
                resultat = a + b;
                break;
            case "-":
                resultat = a - b;
                break;
            case "*":
                resultat = a * b;
                break;
            case "/":
                if (b == 0) {
                    Console.WriteLine("Erreur : division par zéro !");
                    return;
                }
                resultat = (double)a / b;
                break;
            default:
                Console.WriteLine("Opérateur non reconnu !");
                return;
        }

        Console.WriteLine($"Résultat : {a} {operateur} {b} = {resultat}");
    }
}

