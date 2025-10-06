using UnityEngine.Events;
using UnityEngine;

[System.Serializable]
public class GameObjectEvent : UnityEvent<GameObject> { };

[System.Serializable]
public class ObjectEvent : UnityEvent<object> { };

[System.Serializable]
public class VectorEvent : UnityEvent<Vector3> { };

[System.Serializable]
public class VariantEvent : UnityEvent<object> { };

[System.Serializable]
public class FloatEvent : UnityEvent<float> { };

[System.Serializable]
public class IntEvent : UnityEvent<int> { };

[System.Serializable]
public class StringEvent : UnityEvent<string> { };

[System.Serializable]
public class ImageEvent : UnityEvent<Sprite> { };

public delegate void NotificationEvent();
public delegate void NotificationEvent<T>(T value);

