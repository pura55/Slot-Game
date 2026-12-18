using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// class explanation
/// </summary>
public static class SceneSpawn
{
    #region Public Methods
    // ownerと同じシーンに生成します
    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Component owner) where T : Object
    {
        return Spawn(prefab, position, rotation, owner.gameObject.scene);
    }

    // 指定したシーンに生成します
    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Scene scene) where T : Object
    {
        T instance = Object.Instantiate(prefab, position, rotation);

        GameObject go = instance as GameObject;
        if (go == null && instance is Component component) go = component.gameObject;

        if (go != null) SceneManager.MoveGameObjectToScene(go, scene);
        return instance;
    }
    #endregion
}
