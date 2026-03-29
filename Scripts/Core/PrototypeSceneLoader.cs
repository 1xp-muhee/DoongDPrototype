using UnityEngine;
using UnityEngine.SceneManagement;

namespace DoongD.Core
{
    public class PrototypeSceneLoader : MonoBehaviour
    {
        public string mainNestSceneName = "MainNest";
        public string battleSceneName = "BattlePrototype";
        public string outsideActionSceneName = "OutsideAction";

        public void LoadMainNest() => SceneManager.LoadScene(mainNestSceneName);
        public void LoadBattlePrototype() => SceneManager.LoadScene(battleSceneName);
        public void LoadOutsideAction() => SceneManager.LoadScene(outsideActionSceneName);

        public void ReloadCurrentScene()
        {
            var activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.name);
        }
    }
}
