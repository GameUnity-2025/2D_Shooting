using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts
{
    public class MainMenu : MonoBehaviour
    {
        // Hàm này được gọi khi nhấn nút Play
        public void PlayGame()
        {
            // Load Level1 (scene index = 1 trong Build Settings)
            SceneManager.LoadScene(1);
        }

        // Hàm này được gọi khi nhấn Quit
        public void QuitGame()
        {
            Debug.Log("Quit Game!");
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
