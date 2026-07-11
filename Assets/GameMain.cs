using UnityEngine;
using PokerPredictor.Capture;
using PokerPredictor.Recognition;
using PokerPredictor.Core;

public class GameMain : MonoBehaviour
{
    public int captureWidth = 400;
    public int captureHeight = 200;
    
    // Will be calculated dynamically
    private int captureX = 0;
    private int captureY = 0;

    // Optional: A RawImage to display the captured screen for debugging
    public UnityEngine.UI.RawImage debugDisplay;

    private CardRecognizer cardRecognizer;
    private Texture2D lastCapturedTexture;

    void Start()
    {
        cardRecognizer = new CardRecognizer();
        Debug.Log("Poker Predictor Initialized.");
        
        // Calculate bottom-center coordinates using Windows API to match BitBlt's coordinate system exactly.
        int screenWidth = ScreenCapturer.GetSystemMetrics(ScreenCapturer.SM_CXSCREEN);
        int screenHeight = ScreenCapturer.GetSystemMetrics(ScreenCapturer.SM_CYSCREEN);
        
        captureX = (screenWidth / 2) - (captureWidth / 2);
        captureY = screenHeight - captureHeight; // Bottom edge
        
        Debug.Log($"Targeting Bottom Center: Screen({screenWidth}x{screenHeight}), CaptureRegion({captureX}, {captureY}, {captureWidth}, {captureHeight})");
    }

    void Update()
    {
        // For testing, press Space to capture and recognize
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PerformCaptureAndRecognition();
        }
    }

    private void PerformCaptureAndRecognition()
    {
        // 1. Capture the specified region
        if (lastCapturedTexture != null)
        {
            Destroy(lastCapturedTexture);
        }

        // Note: Windows coordinates have (0,0) at top-left.
        lastCapturedTexture = ScreenCapturer.CaptureRegion(captureX, captureY, captureWidth, captureHeight);

        // Display for debugging if a RawImage is assigned
        if (debugDisplay != null)
        {
            debugDisplay.texture = lastCapturedTexture;
        }

        // 2. Recognize the player's hand from the captured texture
        Card[] hand = cardRecognizer.RecognizePlayerHand(lastCapturedTexture);

        // 3. Log the result
        string handStr = string.Join(", ", System.Array.ConvertAll(hand, c => c.ToString()));
        Debug.Log($"[Poker Predictor] Recognized Hand: {handStr}");
    }
}
