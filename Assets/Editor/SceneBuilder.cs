#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PokerPredictor.EditorTools
{
    public class SceneBuilder : EditorWindow
    {
        [MenuItem("PokerPredictor/Setup Main Scene")]
        public static void SetupScene()
        {
            // 1. Create GameManager
            GameObject gameManagerObj = new GameObject("GameManager");
            GameMain gameMain = gameManagerObj.AddComponent<GameMain>();

            // 2. Setup Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // 3. Setup EventSystem
            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject eventSystemObj = new GameObject("EventSystem");
                eventSystemObj.AddComponent<EventSystem>();
                eventSystemObj.AddComponent<StandaloneInputModule>();
            }

            // 4. Setup Debug RawImage
            GameObject debugImageObj = new GameObject("DebugDisplay_RawImage");
            debugImageObj.transform.SetParent(canvasObj.transform, false);
            RawImage rawImage = debugImageObj.AddComponent<RawImage>();
            
            // Adjust RectTransform
            RectTransform rect = debugImageObj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0); // Bottom-left
            rect.anchorMax = new Vector2(0, 0);
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = new Vector2(10, 10); // 10px padding from bottom-left
            rect.sizeDelta = new Vector2(400, 200); // Match capture size

            // 5. Link RawImage to GameMain
            gameMain.debugDisplay = rawImage;

            // Set as dirty so the user can save it
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            Debug.Log("[PokerPredictor] Scene setup complete! You can now press Play and test the capture by pressing Space.");
        }
    }
}
#endif
