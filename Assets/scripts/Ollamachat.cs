using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using System.Collections;
using System.Text;

public class OllamaDatingSim : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField playerInput;
    public TextMeshProUGUI aiText;

    [Header("Dating System")]
    public int affection = 0;

    // REQUEST FORMAT
    [System.Serializable]
    public class OllamaRequest
    {
        public string model;
        public string prompt;
        public bool stream;
    }

    // RESPONSE FORMAT
    [System.Serializable]
    public class OllamaResponse
    {
        public string response;
    }

    // BUTTON FUNCTION
    public void SendMessageToAI()
    {
        string message = playerInput.text;

        if (message == "")
            return;

        StartCoroutine(SendToOllama(message));

        playerInput.text = "";
    }

    IEnumerator SendToOllama(string message)
    {
        // AFFECTION SYSTEM

        string lowerMessage = message.ToLower();

        if (lowerMessage.Contains("love"))
            affection += 10;

        if (lowerMessage.Contains("cute"))
            affection += 5;

        if (lowerMessage.Contains("beautiful"))
            affection += 5;

        if (lowerMessage.Contains("hate"))
            affection -= 10;

        // EMOTION STATE

        string mood = ":|";

        if (affection < 0)
            mood = ">:(";

        else if (affection >= 0 && affection < 20)
            mood = ":)";

        else if (affection >= 20 && affection < 50)
            mood = "^^";

        else if (affection >= 50)
            mood = "<3";

        // AI PERSONALITY PROMPT

        string personalityPrompt =
            "You are Zara, a charming African university student in a dating sim. " +
            "You are romantic, playful, emotional, and warm. " +
            "Always include your current mood emoji naturally at the end of your sentence. " +
            "Current mood emoji: " + mood + ". " +
            "Current affection level: " + affection + ". " +
            "Keep responses short and natural. " +
            "Never break character. " +
            "Player says: " + message;

        // CREATE REQUEST

        OllamaRequest requestData = new OllamaRequest
        {
            model = "llama3",
            prompt = personalityPrompt,
            stream = false
        };

        string json = JsonUtility.ToJson(requestData);

        // CONNECT TO OLLAMA

        UnityWebRequest request = new UnityWebRequest(
            "http://localhost:11434/api/generate",
            "POST"
        );

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");

        // SEND REQUEST

        yield return request.SendWebRequest();

        // GET RESPONSE

        if (request.result == UnityWebRequest.Result.Success)
        {
            string result = request.downloadHandler.text;

            OllamaResponse response =
                JsonUtility.FromJson<OllamaResponse>(result);

            aiText.text = response.response;
        }
        else
        {
            aiText.text = "Could not connect to Ollama :(";
        }
    }
}