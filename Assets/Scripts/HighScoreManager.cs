using System.IO;
using UnityEngine;

[System.Serializable]
// clase para guardar datos del high score en json
public class HighScoreData
{
    public int score; // valor del high score
}

public static class HighScoreManager
{
    private static string ruta = "highscore.json"; // archivo donde se guarda el high score

    public static int CargarHighScore()
    {
        try
        {
            string json = File.ReadAllText(ruta); // lee el archivo
            return JsonUtility.FromJson<HighScoreData>(json).score; // convierte json a objeto y retorna score
        }
        catch (FileNotFoundException)
        {
            GuardarHighScore(0); // si no existe, crea archivo con 0
            return 0;
        }
    }

    public static void GuardarHighScore(int score)
    {
        HighScoreData data = new HighScoreData { score = score }; // crea objeto con score
        string json = JsonUtility.ToJson(data);                  // convierte a json
        File.WriteAllText(ruta, json);                           // guarda en archivo
    }
}
